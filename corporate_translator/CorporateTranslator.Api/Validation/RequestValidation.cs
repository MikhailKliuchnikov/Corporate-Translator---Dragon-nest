namespace CorporateTranslator.Api.Validation;

public static class RequestValidation
{
    public const int MaxTextInputLength = 20_000;
    public const int MaxCustomPromptLength = 1_000;

    public static readonly string[] AllowedClients =
    [
        "website",
        "browser_extension",
        "desktop"
    ];
}
