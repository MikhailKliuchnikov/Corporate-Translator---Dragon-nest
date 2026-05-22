using CorporateTranslator.Api.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Requests;

public class ChatMessageDTO
{
    [Required(ErrorMessage = "role is required.")]
    [NotWhiteSpace(ErrorMessage = "role must not be empty.")]
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    [Required(ErrorMessage = "content is required.")]
    [NotWhiteSpace(ErrorMessage = "content must not be empty.")]
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}
