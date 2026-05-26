using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;

namespace CorporateTranslator.Api.Services.OpenAI;

public interface IOpenAiService
{
    Task<TranslationResponse> CreateTranslationResponseAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default);

    Task<ChatResponse> CreateChatResponseAsync(
        IEnumerable<ChatMessageDTO> messages,
        CancellationToken cancellationToken = default);

    Task<TranscriptionResponse> TranscribeAudioAsync(
        IFormFile audioFile,
        CancellationToken cancellationToken = default);
}
