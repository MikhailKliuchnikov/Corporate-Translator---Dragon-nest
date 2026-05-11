using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Requests;

public class TranslationRequest
{
    [Required]
    [JsonPropertyName("text_input")]
    public string TextInput { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("declared_tone")]
    public string DeclaredTone { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("declared_language")]
    public string DeclaredLanguage { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("target_language")]
    public string TargetLanguage { get; set; } = string.Empty;
}
