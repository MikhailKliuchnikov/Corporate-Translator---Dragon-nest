using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Prompts;
using CorporateTranslator.Api.Services.OpenAI;
using System.Text.Json;

namespace CorporateTranslator.Api.Services.Translation;

public class TranslationService : ITranslationService
{
    private readonly IOpenAiService _openAiService;

    public TranslationService(IOpenAiService openAiService)
    {
        _openAiService = openAiService;
    }

    public async Task<TranslationResponse> TranslateText(TranslationRequest request)
    {
        var userPrompt = JsonSerializer.Serialize(request);

        return await _openAiService.CreateTranslationResponseAsync(
            PromptTemplates.CorporateTranslatorPrompt,
            userPrompt);
    }
}
