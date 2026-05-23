namespace CorporateTranslator.Api.Models.Telemetry;

public class UsageEvent
{
    public long Id { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
    public string? UserId { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string? PromptKey { get; set; }
    public string? Client { get; set; }
    public int? InputLength { get; set; }
    public long? AudioBytes { get; set; }
    public long DurationMs { get; set; }
    public int StatusCode { get; set; }
    public bool Succeeded { get; set; }
    public string? ErrorCategory { get; set; }
    public string? OpenAiModel { get; set; }
    public string? OpenAiAudioModel { get; set; }
}
