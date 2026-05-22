using CorporateTranslator.Api.Services.Prompts;
using CorporateTranslator.Api.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Requests;

public class TranslationRequest : IValidatableObject
{
    [Required(ErrorMessage = "text_input is required.")]
    [NotWhiteSpace(ErrorMessage = "text_input must not be empty.")]
    [MaxLength(RequestValidation.MaxTextInputLength, ErrorMessage = "text_input must be 20000 characters or fewer.")]
    [JsonPropertyName("text_input")]
    public string TextInput { get; set; } = string.Empty;

    [Required(ErrorMessage = "prompt is required.")]
    [NotWhiteSpace(ErrorMessage = "prompt must not be empty.")]
    [JsonPropertyName("prompt")]
    public string Prompt { get; set; } = string.Empty;

    [MaxLength(RequestValidation.MaxCustomPromptLength, ErrorMessage = "custom_prompt must be 1000 characters or fewer.")]
    [JsonPropertyName("custom_prompt")]
    public string CustomPrompt { get; set; } = string.Empty;

    [NotWhiteSpace(ErrorMessage = "client must not be empty.")]
    [AllowedClient(ErrorMessage = "client must be one of: website, browser_extension, desktop.")]
    [JsonPropertyName("client")]
    public string? Client { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if ((Prompt ?? string.Empty).Trim().Equals(PromptResolver.CustomPromptKey, StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrWhiteSpace(CustomPrompt))
        {
            yield return new ValidationResult(
                "custom_prompt is required when prompt is custom_prompt.",
                [nameof(CustomPrompt)]);
        }
    }
}
