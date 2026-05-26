namespace CorporateTranslator.Api.Options;

public class OpenAiOptions
{
    public const string DefaultModel = "gpt-4.1-mini";
    public const string DefaultAudioModel = "whisper-1";
    public const int DefaultRequestTimeoutSeconds = 60;
    public const int DefaultAudioRequestTimeoutSeconds = 120;

    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = DefaultModel;
    public string AudioModel { get; set; } = DefaultAudioModel;
    public int RequestTimeoutSeconds { get; set; } = DefaultRequestTimeoutSeconds;
    public int AudioRequestTimeoutSeconds { get; set; } = DefaultAudioRequestTimeoutSeconds;
}
