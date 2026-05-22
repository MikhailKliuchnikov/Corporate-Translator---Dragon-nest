using CorporateTranslator.Api.Services.Prompts;
using CorporateTranslator.Api.Validation;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTranslator.Api.Models.Requests;

public class VoiceTranslationRequest : IValidatableObject
{
    [Required(ErrorMessage = "audioFile is required.")]
    [FromForm(Name = "audioFile")]
    public IFormFile? AudioFile { get; set; }

    [Required(ErrorMessage = "prompt is required.")]
    [NotWhiteSpace(ErrorMessage = "prompt must not be empty.")]
    [FromForm(Name = "prompt")]
    public string Prompt { get; set; } = string.Empty;

    [MaxLength(RequestValidation.MaxCustomPromptLength, ErrorMessage = "custom_prompt must be 1000 characters or fewer.")]
    [FromForm(Name = "custom_prompt")]
    public string CustomPrompt { get; set; } = string.Empty;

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
