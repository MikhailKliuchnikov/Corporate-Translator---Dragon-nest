using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.Translation;
using CorporateTranslator.Api.Services.OpenAI;

namespace CorporateTranslator.Api.Services.Voice;

public class VoiceService : IVoiceService
{
    private readonly IOpenAiService _openAiService;
    private readonly ITranslationService _translationService;

    public VoiceService(
        IOpenAiService openAiService,
        ITranslationService translationService)
    {
        _openAiService = openAiService;
        _translationService = translationService;
    }

    public Task<TranscriptionResponse> TranscribeVoiceAsync(
        IFormFile audioFile,
        CancellationToken cancellationToken = default)
    {
        return _openAiService.TranscribeAudioAsync(audioFile, cancellationToken);
    }

    public async Task<VoiceTranslationResponse> TranslateVoiceAsync(
        IFormFile audioFile,
        string prompt,
        string customPrompt,
        CancellationToken cancellationToken = default)
    {
        var transcription = await _openAiService.TranscribeAudioAsync(
            audioFile,
            cancellationToken);

        var translation = await _translationService.TranslateText(
            new TranslationRequest
            {
                TextInput = transcription.Transcript,
                Prompt = prompt,
                CustomPrompt = customPrompt,
                Client = "voice"
            },
            cancellationToken);

        return new VoiceTranslationResponse
        {
            Transcript = transcription.Transcript,
            Prompt = translation.Prompt,
            CustomPrompt = translation.CustomPrompt,
            TranslatedText = translation.Output,
            Error = translation.Error,
            Warnings = translation.Warnings,
            Confidence = translation.Confidence
        };
    }
}
