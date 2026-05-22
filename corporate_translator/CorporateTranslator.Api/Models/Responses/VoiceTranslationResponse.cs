using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Responses;

public class VoiceTranslationResponse
{
    [JsonPropertyName("transcript")]
    public string Transcript { get; set; } = string.Empty;

    [JsonPropertyName("prompt")]
    public string Prompt { get; set; } = string.Empty;

    [JsonPropertyName("custom_prompt")]
    public string CustomPrompt { get; set; } = string.Empty;

    [JsonPropertyName("translatedText")]
    public string TranslatedText { get; set; } = string.Empty;

    [JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonPropertyName("warnings")]
    public string[]? Warnings { get; set; } = [];

    [JsonPropertyName("confidence")]
    public string Confidence { get; set; } = string.Empty;
}
