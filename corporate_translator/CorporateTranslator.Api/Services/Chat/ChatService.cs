using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.OpenAI;

namespace CorporateTranslator.Api.Services.Chat;

public class ChatService : IChatService
{
    private readonly IOpenAiService _openAiService;

    public ChatService(IOpenAiService openAiService)
    {
        _openAiService = openAiService;
    }

    public Task<ChatResponse> CreateChatReplyAsync(IEnumerable<ChatMessageDTO> messages)
    {
        return _openAiService.CreateChatResponseAsync(messages);
    }
}
