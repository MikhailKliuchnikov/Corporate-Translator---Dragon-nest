using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Services.Prompts;

public class PromptDefinition
{
    [JsonPropertyName("key")]
    public string Key { get; init; } = string.Empty;

    [JsonPropertyName("label")]
    public string Label { get; init; } = string.Empty;

    [JsonPropertyName("uses_custom_prompt")]
    public bool UsesCustomPrompt { get; init; }
}
