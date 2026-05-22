using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.Voice;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTranslator.Api.Controllers
{
    [Route("voice")]
    [ApiController]
    public class VoiceController : ControllerBase
    {
        private readonly IVoiceService _voiceService;

        public VoiceController(IVoiceService voiceService)
        {
            _voiceService = voiceService;
        }

        [HttpPost]
        [HttpPost("/api/v1/voice")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<VoiceTranslationResponse>> CreateVoiceResponse(
            [FromForm] VoiceTranslationRequest request)
        {
            if (request.AudioFile is null)
            {
                return BadRequest(new { error = "Audio file is required." });
            }

            var response = await _voiceService.TranslateVoiceAsync(
                request.AudioFile,
                request.Prompt,
                request.CustomPrompt);

            return Ok(response);
        }
    }
}
