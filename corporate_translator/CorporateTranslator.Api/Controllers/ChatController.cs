using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.Chat;
using CorporateTranslator.Api.Telemetry;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTranslator.Api.Controllers
{
    [Route("chat")]
    [ApiController]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly IUsageEventRecorder _usageEventRecorder;

        public ChatController(
            IChatService chatService,
            IUsageEventRecorder usageEventRecorder)
        {
            _chatService = chatService;
            _usageEventRecorder = usageEventRecorder;
        }

        [HttpPost]
        public async Task<ActionResult<ChatResponse>> CreateChatResponse(
            [FromBody] ChatRequest request)
        {
            _usageEventRecorder.Current.Endpoint = "chat";
            _usageEventRecorder.Current.InputLength = request.Messages
                .Where(message => message.Content is not null)
                .Sum(message => message.Content.Length);

            var response = await _chatService.CreateChatReplyAsync(
                request.Messages,
                HttpContext.RequestAborted);
            return Ok(response);
        }
    }
}
