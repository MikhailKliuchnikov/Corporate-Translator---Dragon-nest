using CorporateTranslator.Api.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Requests;

public class ChatRequest : IValidatableObject
{
    [Required(ErrorMessage = "messages is required.")]
    [MinLength(1, ErrorMessage = "messages must contain at least one message.")]
    [JsonPropertyName("messages")]
    public List<ChatMessageDTO> Messages { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Messages.Count > RequestValidation.MaxChatMessages)
        {
            yield return new ValidationResult(
                $"messages must contain {RequestValidation.MaxChatMessages} messages or fewer.",
                [nameof(Messages)]);
        }

        var totalContentLength = Messages
            .Where(message => message.Content is not null)
            .Sum(message => message.Content.Length);

        if (totalContentLength > RequestValidation.MaxChatContentLength)
        {
            yield return new ValidationResult(
                $"messages content must be {RequestValidation.MaxChatContentLength} characters or fewer in total.",
                [nameof(Messages)]);
        }
    }
}
