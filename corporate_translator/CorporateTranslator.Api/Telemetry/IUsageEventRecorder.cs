namespace CorporateTranslator.Api.Telemetry;

public interface IUsageEventRecorder
{
    UsageTelemetryContext Current { get; }
}
