using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.OpenAI;
using CorporateTranslator.Api.Services.Translation;
using CorporateTranslator.Api.Services.Voice;
using Microsoft.AspNetCore.Http;

namespace CorporateTranslator.Api.Tests;

public class VoiceServiceTests
{
    [Fact]
    public async Task TranslateVoiceAsync_UsesSimplifyPromptForTranslation()
    {
        var openAi = new TranscribingOpenAiService("We should synergize the roadmap.");
        var translation = new RecordingTranslationService();
        var service = new VoiceService(openAi, translation);
        var audioFile = new FormFile(Stream.Null, 0, 0, "audioFile", "voice.wav");

        var response = await service.TranslateVoiceAsync(audioFile, "simplify", customPrompt: "");

        Assert.Equal("We should synergize the roadmap.", translation.LastRequest?.TextInput);
        Assert.Equal("simplify", translation.LastRequest?.Prompt);
        Assert.Equal("voice", translation.LastRequest?.Client);
        Assert.Equal("simplify", response.Prompt);
        Assert.Equal("translated voice", response.TranslatedText);
        Assert.Equal("low certainty", response.Error);
        Assert.Equal(["Check the source wording."], response.Warnings);
        Assert.Equal("72%", response.Confidence);
    }

    private sealed class TranscribingOpenAiService(string transcript) : IOpenAiService
    {
        public Task<TranslationResponse> CreateTranslationResponseAsync(string systemPrompt, string userPrompt)
        {
            throw new NotImplementedException();
        }

        public Task<ChatResponse> CreateChatResponseAsync(IEnumerable<ChatMessageDTO> messages)
        {
            throw new NotImplementedException();
        }

        public Task<TranscriptionResponse> TranscribeAudioAsync(IFormFile audioFile)
        {
            return Task.FromResult(new TranscriptionResponse
            {
                Transcript = transcript
            });
        }
    }

    private sealed class RecordingTranslationService : ITranslationService
    {
        public TranslationRequest? LastRequest { get; private set; }

        public Task<TranslationResponse> TranslateText(TranslationRequest request)
        {
            LastRequest = request;

            return Task.FromResult(new TranslationResponse
            {
                Prompt = request.Prompt,
                CustomPrompt = request.CustomPrompt,
                Output = "translated voice",
                Error = "low certainty",
                Warnings = ["Check the source wording."],
                Confidence = "72%"
            });
        }
    }
}
