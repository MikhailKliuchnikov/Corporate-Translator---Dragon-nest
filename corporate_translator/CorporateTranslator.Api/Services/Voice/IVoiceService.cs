using CorporateTranslator.Api.Models.Responses;

namespace CorporateTranslator.Api.Services.Voice;

public interface IVoiceService
{
    Task<TranscriptionResponse> TranscribeVoiceAsync(IFormFile audioFile);
    Task<VoiceTranslationResponse> TranslateVoiceAsync(
        IFormFile audioFile,
        string prompt,
        string customPrompt);
}
