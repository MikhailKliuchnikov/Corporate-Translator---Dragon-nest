namespace CorporateTranslator.Api.Telemetry;

public class UsageEventRecorder : IUsageEventRecorder
{
    public UsageTelemetryContext Current { get; } = new();
}
