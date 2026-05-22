using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.Translation;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTranslator.Api.Controllers
{
    [Route("translate")]
    [ApiController]
    public class TranslationController : ControllerBase
    {
        private readonly ITranslationService _translationService;

        public TranslationController(ITranslationService translationService)
        {
            _translationService = translationService;
        }

        [HttpPost]
        [HttpPost("/api/v1/translate")]
        public async Task<ActionResult<TranslationResponse>> Translate(
            [FromBody] TranslationRequest request)
        {
            var response = await _translationService.TranslateText(request);
            return Ok(response);
        }
    }
}
