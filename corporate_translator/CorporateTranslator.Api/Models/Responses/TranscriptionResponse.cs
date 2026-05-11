using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Responses;

public class TranscriptionResponse
{
    [JsonPropertyName("transcript")]
    public string Transcript { get; set; } = string.Empty;
}
