using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.Voice;
using CorporateTranslator.Api.Telemetry;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTranslator.Api.Controllers
{
    [Route("voice")]
    [ApiController]
    [Authorize]
    public class VoiceController : ControllerBase
    {
        private readonly IVoiceService _voiceService;
        private readonly IUsageEventRecorder _usageEventRecorder;

        public VoiceController(
            IVoiceService voiceService,
            IUsageEventRecorder usageEventRecorder)
        {
            _voiceService = voiceService;
            _usageEventRecorder = usageEventRecorder;
        }

        [HttpPost]
        [HttpPost("/api/v1/voice")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<VoiceTranslationResponse>> CreateVoiceResponse(
            [FromForm] VoiceTranslationRequest request)
        {
            _usageEventRecorder.Current.Endpoint = "voice";
            _usageEventRecorder.Current.PromptKey = request.Prompt?.Trim().ToLowerInvariant();
            _usageEventRecorder.Current.Client = "voice";
            _usageEventRecorder.Current.AudioBytes = request.AudioFile?.Length;

            if (request.AudioFile is null)
            {
                return BadRequest(new { error = "Audio file is required." });
            }

            var response = await _voiceService.TranslateVoiceAsync(
                request.AudioFile,
                request.Prompt ?? string.Empty,
                request.CustomPrompt ?? string.Empty,
                HttpContext.RequestAborted);

            return Ok(response);
        }
    }
}
