using System.Security.Claims;

namespace CorporateTranslator.Api.RateLimiting;

public static class RateLimitPartitionKeys
{
    public static string UserOrIp(HttpContext context)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!string.IsNullOrWhiteSpace(userId))
        {
            return $"user:{userId}";
        }

        return Ip(context);
    }

    public static string Ip(HttpContext context)
    {
        return $"ip:{context.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";
    }
}
