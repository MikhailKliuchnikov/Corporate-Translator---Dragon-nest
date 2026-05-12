using Microsoft.AspNetCore.Mvc;

namespace CorporateTranslator.Api.Controllers
{
    [ApiController]
    public class MetadataController : ControllerBase
    {
        [HttpGet("health")]
        public IActionResult GetHealth()
        {
            return Ok(new
            {
                status = "ok",
                service = "CorporateTranslator.Api"
            });
        }

        [HttpGet("capabilities")]
        public IActionResult GetCapabilities()
        {
            return Ok(new
            {
                languages = new[] { "english", "swedish", "corporate" },
                tones = new[] { "legal", "plain", "professional", "sarcastic", "simple", "friendly" },
                features = new[] { "translation", "chat", "voiceTranslation" }
            });
        }
    }
}
