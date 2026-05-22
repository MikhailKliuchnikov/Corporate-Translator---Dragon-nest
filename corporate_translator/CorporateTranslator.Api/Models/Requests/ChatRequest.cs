using CorporateTranslator.Api.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Requests;

public class ChatRequest
{
    [Required(ErrorMessage = "messages is required.")]
    [MinLength(1, ErrorMessage = "messages must contain at least one message.")]
    [JsonPropertyName("messages")]
    public List<ChatMessageDTO> Messages { get; set; } = [];
}
