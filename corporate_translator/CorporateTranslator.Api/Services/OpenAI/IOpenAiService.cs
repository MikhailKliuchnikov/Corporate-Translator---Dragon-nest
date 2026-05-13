using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;

namespace CorporateTranslator.Api.Services.OpenAI;

public interface IOpenAiService
{
    Task<TranslationResponse> CreateTranslationResponseAsync(string systemPrompt, string userPrompt);
    Task<ChatResponse> CreateChatResponseAsync(IEnumerable<ChatMessageDTO> messages);
    Task<TranscriptionResponse> TranscribeAudioAsync(IFormFile audioFile);
}
