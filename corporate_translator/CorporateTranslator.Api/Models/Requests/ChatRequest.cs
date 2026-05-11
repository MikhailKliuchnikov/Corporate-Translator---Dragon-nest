using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Requests;

public class ChatRequest
{
    [Required]
    [JsonPropertyName("messages")]
    public List<ChatMessageDTO> Messages { get; set; } = [];
}
