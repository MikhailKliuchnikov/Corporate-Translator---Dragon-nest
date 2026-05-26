namespace CorporateTranslator.Api.Validation;

public static class RequestValidation
{
    public const int MaxTextInputLength = 20_000;
    public const int MaxCustomPromptLength = 1_000;
    public const int MaxChatMessages = 20;
    public const int MaxChatContentLength = 12_000;
    public const long MaxVoiceAudioBytes = 10 * 1024 * 1024;

    public static readonly string[] AllowedClients =
    [
        "website",
        "browser_extension",
        "desktop"
    ];

    public static readonly string[] AllowedAudioContentTypes =
    [
        "audio/mpeg",
        "audio/mp3",
        "audio/wav",
        "audio/x-wav",
        "audio/mp4",
        "audio/m4a",
        "audio/webm",
        "audio/ogg"
    ];

    public static readonly string[] AllowedAudioExtensions =
    [
        ".mp3",
        ".wav",
        ".mp4",
        ".m4a",
        ".webm",
        ".ogg"
    ];
}
