namespace CorporateTranslator.Api.Telemetry;

public class UsageTelemetryContext
{
    public string? Endpoint { get; set; }
    public string? PromptKey { get; set; }
    public string? Client { get; set; }
    public int? InputLength { get; set; }
    public long? AudioBytes { get; set; }
}
