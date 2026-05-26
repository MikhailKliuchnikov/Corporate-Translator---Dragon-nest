namespace CorporateTranslator.Api.Options;

public class RateLimitOptions
{
    public int AiRequestsPerMinute { get; set; } = 60;
    public int AiRequestsPerDay { get; set; } = 1_000;
    public int VoiceRequestsPerMinute { get; set; } = 10;
    public int VoiceRequestsPerDay { get; set; } = 100;
    public int AuthRequestsPerMinute { get; set; } = 20;
    public int PublicRequestsPerMinute { get; set; } = 120;
}
