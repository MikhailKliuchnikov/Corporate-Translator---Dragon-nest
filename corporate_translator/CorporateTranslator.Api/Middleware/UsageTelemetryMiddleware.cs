using CorporateTranslator.Api.Data;
using CorporateTranslator.Api.Models.Telemetry;
using CorporateTranslator.Api.Options;
using CorporateTranslator.Api.Telemetry;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Security.Claims;

namespace CorporateTranslator.Api.Middleware;

public class UsageTelemetryMiddleware
{
    public const string ErrorCategoryItemKey = "usage_error_category";

    private readonly RequestDelegate _next;
    private readonly ILogger<UsageTelemetryMiddleware> _logger;

    public UsageTelemetryMiddleware(
        RequestDelegate next,
        ILogger<UsageTelemetryMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IUsageEventRecorder recorder,
        IOptions<OpenAiOptions> openAiOptions,
        IServiceScopeFactory scopeFactory)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            await PersistUsageEventAsync(context, recorder.Current, openAiOptions.Value, scopeFactory, stopwatch.ElapsedMilliseconds);
        }
    }

    private async Task PersistUsageEventAsync(
        HttpContext context,
        UsageTelemetryContext telemetry,
        OpenAiOptions openAiOptions,
        IServiceScopeFactory scopeFactory,
        long durationMs)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var endpoint = telemetry.Endpoint ?? ResolveEndpointName(context);
            var statusCode = context.Response.StatusCode;

            dbContext.UsageEvents.Add(new UsageEvent
            {
                OccurredAtUtc = DateTime.UtcNow,
                UserId = context.User.FindFirstValue(ClaimTypes.NameIdentifier),
                IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                Endpoint = endpoint,
                PromptKey = telemetry.PromptKey,
                Client = telemetry.Client,
                InputLength = telemetry.InputLength,
                AudioBytes = telemetry.AudioBytes,
                DurationMs = durationMs,
                StatusCode = statusCode,
                Succeeded = statusCode is >= 200 and < 400,
                ErrorCategory = ResolveErrorCategory(context, statusCode),
                OpenAiModel = IsOpenAiEndpoint(endpoint) ? openAiOptions.Model : null,
                OpenAiAudioModel = endpoint == "voice" ? openAiOptions.AudioModel : null
            });

            await dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to persist usage telemetry.");
        }
    }

    private static string ResolveEndpointName(HttpContext context)
    {
        var path = context.Request.Path.Value?.Trim('/').ToLowerInvariant() ?? string.Empty;

        if (path.StartsWith("api/v1/", StringComparison.Ordinal))
        {
            path = path["api/v1/".Length..];
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            return "unknown";
        }

        return path.Split('/')[0] switch
        {
            "translate" => "translate",
            "chat" => "chat",
            "voice" => "voice",
            "auth" => $"auth.{path.Split('/').ElementAtOrDefault(1) ?? "unknown"}",
            "capabilities" => "capabilities",
            "health" => "health",
            "swagger" => "swagger",
            "admin" => path.Replace('/', '.'),
            _ => path.Replace('/', '.')
        };
    }

    private static string? ResolveErrorCategory(HttpContext context, int statusCode)
    {
        if (context.Items.TryGetValue(ErrorCategoryItemKey, out var category)
            && category is string text
            && !string.IsNullOrWhiteSpace(text))
        {
            return text;
        }

        return statusCode switch
        {
            400 => "validation_or_business_error",
            401 => "unauthorized",
            403 => "forbidden",
            429 => "rate_limited",
            >= 500 => "unhandled_error",
            _ => null
        };
    }

    private static bool IsOpenAiEndpoint(string endpoint)
    {
        return endpoint is "translate" or "chat" or "voice";
    }
}
