using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.OpenAI;
using CorporateTranslator.Api.Services.Prompts;
using CorporateTranslator.Api.Services.Translation;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace CorporateTranslator.Api.Tests;

public class TranslationServiceTests
{
    [Fact]
    public async Task TranslateText_StampsTrustedResponseFields()
    {
        var openAi = new RecordingOpenAiService
        {
            TranslationResponse = new TranslationResponse
            {
                GivenInput = "model input",
                Prompt = "model prompt",
                CustomPrompt = "model custom prompt",
                Output = "Plain human wording"
            }
        };
        var service = new TranslationService(openAi, new PromptResolver());

        var response = await service.TranslateText(new TranslationRequest
        {
            TextInput = "  Move fast and align stakeholders.  ",
            Prompt = " CUSTOM_PROMPT ",
            CustomPrompt = "  Make it calmer.  "
        });

        Assert.Equal("Move fast and align stakeholders.", response.GivenInput);
        Assert.Equal("custom_prompt", response.Prompt);
        Assert.Equal("Make it calmer.", response.CustomPrompt);
        Assert.Equal("Plain human wording", response.Output);
    }

    [Fact]
    public async Task TranslateText_PresetPromptClearsCustomPrompt()
    {
        var openAi = new RecordingOpenAiService();
        var service = new TranslationService(openAi, new PromptResolver());

        var response = await service.TranslateText(new TranslationRequest
        {
            TextInput = "Please action this.",
            Prompt = "simplify",
            CustomPrompt = "Make it sarcastic."
        });

        using var userPrompt = JsonDocument.Parse(openAi.LastUserPrompt);

        Assert.Equal("simplify", response.Prompt);
        Assert.Equal(string.Empty, response.CustomPrompt);
        Assert.Equal(string.Empty, userPrompt.RootElement.GetProperty("custom_prompt").GetString());
    }

    private sealed class RecordingOpenAiService : IOpenAiService
    {
        public TranslationResponse TranslationResponse { get; init; } = new()
        {
            Output = "translated"
        };

        public string LastUserPrompt { get; private set; } = string.Empty;

        public Task<TranslationResponse> CreateTranslationResponseAsync(string systemPrompt, string userPrompt)
        {
            LastUserPrompt = userPrompt;
            return Task.FromResult(TranslationResponse);
        }

        public Task<ChatResponse> CreateChatResponseAsync(IEnumerable<ChatMessageDTO> messages)
        {
            throw new NotImplementedException();
        }

        public Task<TranscriptionResponse> TranscribeAudioAsync(IFormFile audioFile)
        {
            throw new NotImplementedException();
        }
    }
}
