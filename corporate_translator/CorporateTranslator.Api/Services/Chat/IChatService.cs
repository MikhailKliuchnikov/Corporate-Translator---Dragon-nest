using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;

namespace CorporateTranslator.Api.Services.Chat;

public interface IChatService
{
    Task<ChatResponse> CreateChatReplyAsync(
        IEnumerable<ChatMessageDTO> messages,
        CancellationToken cancellationToken = default);
}
