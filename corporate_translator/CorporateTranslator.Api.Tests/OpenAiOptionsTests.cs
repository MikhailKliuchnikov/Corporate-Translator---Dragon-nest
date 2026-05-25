using CorporateTranslator.Api.Options;
using Microsoft.Extensions.Configuration;

namespace CorporateTranslator.Api.Tests;

public class OpenAiOptionsTests
{
    [Fact]
    public void Constructor_UsesCurrentModelDefaults()
    {
        var options = new OpenAiOptions();

        Assert.Equal("gpt-4.1-mini", options.Model);
        Assert.Equal("whisper-1", options.AudioModel);
        Assert.Equal(60, options.RequestTimeoutSeconds);
        Assert.Equal(120, options.AudioRequestTimeoutSeconds);
    }

    [Fact]
    public void Configuration_BindsModelNames()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["OpenAI:ApiKey"] = "test-key",
                ["OpenAI:Model"] = "gpt-4.1",
                ["OpenAI:AudioModel"] = "gpt-4o-mini-transcribe",
                ["OpenAI:RequestTimeoutSeconds"] = "45",
                ["OpenAI:AudioRequestTimeoutSeconds"] = "90"
            })
            .Build();

        var options = new OpenAiOptions();
        configuration.GetSection("OpenAI").Bind(options);

        Assert.Equal("test-key", options.ApiKey);
        Assert.Equal("gpt-4.1", options.Model);
        Assert.Equal("gpt-4o-mini-transcribe", options.AudioModel);
        Assert.Equal(45, options.RequestTimeoutSeconds);
        Assert.Equal(90, options.AudioRequestTimeoutSeconds);
    }
}
