using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.Translation;
using CorporateTranslator.Api.Telemetry;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTranslator.Api.Controllers
{
    [Route("translate")]
    [ApiController]
    [Authorize]
    public class TranslationController : ControllerBase
    {
        private readonly ITranslationService _translationService;
        private readonly IUsageEventRecorder _usageEventRecorder;

        public TranslationController(
            ITranslationService translationService,
            IUsageEventRecorder usageEventRecorder)
        {
            _translationService = translationService;
            _usageEventRecorder = usageEventRecorder;
        }

        [HttpPost]
        [HttpPost("/api/v1/translate")]
        public async Task<ActionResult<TranslationResponse>> Translate(
            [FromBody] TranslationRequest request)
        {
            _usageEventRecorder.Current.Endpoint = "translate";
            _usageEventRecorder.Current.PromptKey = request.Prompt?.Trim().ToLowerInvariant();
            _usageEventRecorder.Current.Client = request.Client?.Trim().ToLowerInvariant();
            _usageEventRecorder.Current.InputLength = request.TextInput?.Length;

            var response = await _translationService.TranslateText(
                request,
                HttpContext.RequestAborted);
            return Ok(response);
        }
    }
}
