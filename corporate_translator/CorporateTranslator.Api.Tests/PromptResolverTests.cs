using CorporateTranslator.Api.Services.Prompts;

namespace CorporateTranslator.Api.Tests;

public class PromptResolverTests
{
    [Fact]
    public void Resolve_ReturnsPresetBehavior()
    {
        var resolver = new PromptResolver();

        var behavior = resolver.Resolve(" simplify ", customPrompt: "ignored");

        Assert.Contains("simple", behavior, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Resolve_CustomPromptRequiresText()
    {
        var resolver = new PromptResolver();

        var exception = Assert.Throws<ArgumentException>(
            () => resolver.Resolve(PromptResolver.CustomPromptKey, customPrompt: " "));

        Assert.Equal("custom_prompt is required when prompt is custom_prompt.", exception.Message);
    }

    [Fact]
    public void GetPromptDefinitions_IncludesDarkHumour()
    {
        var resolver = new PromptResolver();

        var keys = resolver.GetPromptDefinitions().Select(prompt => prompt.Key);

        Assert.Contains("dark_humour", keys);
    }
}
