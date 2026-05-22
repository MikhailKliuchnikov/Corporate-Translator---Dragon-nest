using Microsoft.AspNetCore.Mvc;
using CorporateTranslator.Api.Services.Prompts;

namespace CorporateTranslator.Api.Controllers
{
    [ApiController]
    public class MetadataController : ControllerBase
    {
        private readonly IPromptResolver _promptResolver;

        public MetadataController(IPromptResolver promptResolver)
        {
            _promptResolver = promptResolver;
        }

        [HttpGet("health")]
        [HttpGet("/api/v1/health")]
        public IActionResult GetHealth()
        {
            return Ok(new
            {
                status = "ok",
                service = "IT WORKS"
            });
        }

        [HttpGet("capabilities")]
        [HttpGet("/api/v1/capabilities")]
        public IActionResult GetCapabilities()
        {
            return Ok(new
            {
                prompts = _promptResolver.GetPromptDefinitions(),
                clients = new[] { "website", "browser_extension", "desktop" },
                principles = new[]
                {
                    "preserve_meaning",
                    "do_not_invent_facts",
                    "help_people_understand_each_other"
                },
                features = new[] { "translation", "chat", "voiceTranslation" }
            });
        }
    }
}
