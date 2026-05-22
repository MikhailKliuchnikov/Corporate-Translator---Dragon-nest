using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.OpenAI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace CorporateTranslator.Api.Tests;

public class ApiBehaviorTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiBehaviorTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IOpenAiService>();
                services.AddSingleton<IOpenAiService, StubOpenAiService>();
            });
        });
    }

    [Fact]
    public async Task Translate_InvalidPrompt_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "missing_prompt"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Unsupported prompt.", body.GetProperty("error").GetString());
    }

    [Fact]
    public async Task Translate_CustomPromptWithoutText_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "custom_prompt",
            CustomPrompt = ""
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "custom_prompt");
    }

    [Fact]
    public async Task Translate_WhitespaceTextInput_ReturnsValidationError()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "   ",
            Prompt = "simplify"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "text_input");
    }

    [Fact]
    public async Task Translate_TextInputOverMaxLength_ReturnsValidationError()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = new string('a', 20_001),
            Prompt = "simplify"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "text_input");
    }

    [Fact]
    public async Task Translate_CustomPromptOverMaxLength_ReturnsValidationError()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "custom_prompt",
            CustomPrompt = new string('a', 1_001)
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "custom_prompt");
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("voice")]
    [InlineData("   ")]
    public async Task Translate_InvalidClient_ReturnsValidationError(string clientValue)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "simplify",
            Client = clientValue
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "client");
    }

    [Theory]
    [InlineData("website")]
    [InlineData("browser_extension")]
    [InlineData("desktop")]
    public async Task Translate_ValidClient_IsAccepted(string clientValue)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "simplify",
            Client = clientValue
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Voice_MissingAudioFile_ReturnsValidationError()
    {
        var client = _factory.CreateClient();
        using var form = new MultipartFormDataContent
        {
            { new StringContent("simplify"), "prompt" }
        };

        var response = await client.PostAsync("/voice", form);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "audioFile");
    }

    [Fact]
    public async Task Chat_EmptyMessages_ReturnsValidationError()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/chat", new
        {
            messages = Array.Empty<object>()
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "messages");
    }

    [Fact]
    public async Task Chat_WhitespaceContent_ReturnsValidationError()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/chat", new
        {
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = "   "
                }
            }
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "messages[0].content");
    }

    [Fact]
    public async Task Capabilities_ReturnsAllPromptKeysIncludingDarkHumour()
    {
        var client = _factory.CreateClient();

        var response = await client.GetFromJsonAsync<JsonElement>("/capabilities");

        var keys = response
            .GetProperty("prompts")
            .EnumerateArray()
            .Select(prompt => prompt.GetProperty("key").GetString())
            .ToArray();

        Assert.Contains("simplify", keys);
        Assert.Contains("formal", keys);
        Assert.Contains("clarify", keys);
        Assert.Contains("translate_sv", keys);
        Assert.Contains("translate_en", keys);
        Assert.Contains("dark_humour", keys);
        Assert.Contains("custom_prompt", keys);
    }

    private sealed class StubOpenAiService : IOpenAiService
    {
        public Task<TranslationResponse> CreateTranslationResponseAsync(string systemPrompt, string userPrompt)
        {
            return Task.FromResult(new TranslationResponse
            {
                Output = "translated"
            });
        }

        public Task<ChatResponse> CreateChatResponseAsync(IEnumerable<ChatMessageDTO> messages)
        {
            return Task.FromResult(new ChatResponse
            {
                Reply = "chat"
            });
        }

        public Task<TranscriptionResponse> TranscribeAudioAsync(IFormFile audioFile)
        {
            return Task.FromResult(new TranscriptionResponse
            {
                Transcript = "transcript"
            });
        }
    }

    private static void AssertValidationError(JsonElement body, string fieldName)
    {
        Assert.Equal("Validation failed.", body.GetProperty("error").GetString());
        Assert.True(
            body.GetProperty("errors").TryGetProperty(fieldName, out var errors),
            $"Expected validation error for '{fieldName}'. Response: {body}");
        Assert.NotEmpty(errors.EnumerateArray());
    }
}
