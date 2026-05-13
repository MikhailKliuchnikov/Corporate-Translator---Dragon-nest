using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Responses;

public class TranslationResponse
{
    [JsonPropertyName("given_input")]
    public string GivenInput { get; set; } = string.Empty;

    [JsonPropertyName("output")]
    public string Output { get; set; } = string.Empty;

    [JsonPropertyName("declared_tone")]
    public string DeclaredTone { get; set; } = string.Empty;

    [JsonPropertyName("declared_language")]
    public string DeclaredLanguage { get; set; } = string.Empty;

    [JsonPropertyName("confirmed_tone")]
    public string ConfirmedTone { get; set; } = string.Empty;

    [JsonPropertyName("confirmed_language")]
    public string ConfirmedLanguage { get; set; } = string.Empty;

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}
