using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Requests;

public class ChatMessageDTO
{
    [Required]
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}
