using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Responses;

public class ChatResponse
{
    [JsonPropertyName("reply")]
    public string Reply { get; set; } = string.Empty;
}
