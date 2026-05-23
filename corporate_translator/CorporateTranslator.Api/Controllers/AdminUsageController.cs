using CorporateTranslator.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CorporateTranslator.Api.Controllers;

[Route("admin/usage")]
[ApiController]
[Authorize(Policy = "AdminOnly")]
public class AdminUsageController : ControllerBase
{
    private static readonly TimeSpan DefaultRange = TimeSpan.FromDays(7);
    private static readonly TimeSpan MaxRange = TimeSpan.FromDays(90);

    private readonly ApplicationDbContext _dbContext;

    public AdminUsageController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var range = ResolveRange(from, to);

        var items = await _dbContext.UsageEvents
            .AsNoTracking()
            .Where(usageEvent => usageEvent.OccurredAtUtc >= range.From && usageEvent.OccurredAtUtc <= range.To)
            .GroupBy(usageEvent => usageEvent.Endpoint)
            .Select(group => new
            {
                endpoint = group.Key,
                total = group.Count(),
                succeeded = group.Count(usageEvent => usageEvent.Succeeded),
                failed = group.Count(usageEvent => !usageEvent.Succeeded),
                average_duration_ms = group.Average(usageEvent => usageEvent.DurationMs)
            })
            .OrderByDescending(item => item.total)
            .ToArrayAsync();

        return Ok(new
        {
            from = range.From,
            to = range.To,
            items
        });
    }

    [HttpGet("prompts")]
    public Task<IActionResult> GetPrompts([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        return GetCountsByField(from, to, "prompt_key");
    }

    [HttpGet("clients")]
    public Task<IActionResult> GetClients([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        return GetCountsByField(from, to, "client");
    }

    [HttpGet("errors")]
    public Task<IActionResult> GetErrors([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        return GetCountsByField(from, to, "error_category");
    }

    private async Task<IActionResult> GetCountsByField(DateTime? from, DateTime? to, string fieldName)
    {
        var range = ResolveRange(from, to);
        var query = _dbContext.UsageEvents
            .AsNoTracking()
            .Where(usageEvent => usageEvent.OccurredAtUtc >= range.From && usageEvent.OccurredAtUtc <= range.To);

        var items = fieldName switch
        {
            "prompt_key" => await query
                .Where(usageEvent => usageEvent.PromptKey != null)
                .GroupBy(usageEvent => usageEvent.PromptKey)
                .Select(group => new { value = group.Key, count = group.Count() })
                .OrderByDescending(item => item.count)
                .ToArrayAsync(),
            "client" => await query
                .Where(usageEvent => usageEvent.Client != null)
                .GroupBy(usageEvent => usageEvent.Client)
                .Select(group => new { value = group.Key, count = group.Count() })
                .OrderByDescending(item => item.count)
                .ToArrayAsync(),
            "error_category" => await query
                .Where(usageEvent => usageEvent.ErrorCategory != null)
                .GroupBy(usageEvent => usageEvent.ErrorCategory)
                .Select(group => new { value = group.Key, count = group.Count() })
                .OrderByDescending(item => item.count)
                .ToArrayAsync(),
            _ => []
        };

        return Ok(new
        {
            from = range.From,
            to = range.To,
            items
        });
    }

    private static (DateTime From, DateTime To) ResolveRange(DateTime? from, DateTime? to)
    {
        var resolvedTo = (to ?? DateTime.UtcNow).ToUniversalTime();
        var resolvedFrom = (from ?? resolvedTo.Subtract(DefaultRange)).ToUniversalTime();

        if (resolvedTo < resolvedFrom)
        {
            (resolvedFrom, resolvedTo) = (resolvedTo, resolvedFrom);
        }

        if (resolvedTo - resolvedFrom > MaxRange)
        {
            resolvedFrom = resolvedTo.Subtract(MaxRange);
        }

        return (resolvedFrom, resolvedTo);
    }
}
