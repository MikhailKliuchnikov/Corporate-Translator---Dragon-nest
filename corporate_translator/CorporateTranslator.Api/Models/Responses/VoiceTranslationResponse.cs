using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Responses;

public class VoiceTranslationResponse
{
    [JsonPropertyName("transcript")]
    public string Transcript { get; set; } = string.Empty;

    [JsonPropertyName("translatedText")]
    public string TranslatedText { get; set; } = string.Empty;
}
