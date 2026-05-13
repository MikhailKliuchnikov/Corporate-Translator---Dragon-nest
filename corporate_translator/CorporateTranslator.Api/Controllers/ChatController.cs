using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.Chat;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTranslator.Api.Controllers
{
    [Route("chat")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task<ActionResult<ChatResponse>> CreateChatResponse(
            [FromBody] ChatRequest request)
        {
            var response = await _chatService.CreateChatReplyAsync(request.Messages);
            return Ok(response);
        }
    }
}
