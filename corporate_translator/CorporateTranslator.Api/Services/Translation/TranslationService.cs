using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Prompts;
using CorporateTranslator.Api.Services.OpenAI;
using CorporateTranslator.Api.Services.Prompts;
using System.Text.Json;

namespace CorporateTranslator.Api.Services.Translation;

public class TranslationService : ITranslationService
{
    private readonly IOpenAiService _openAiService;
    private readonly IPromptResolver _promptResolver;

    public TranslationService(
        IOpenAiService openAiService,
        IPromptResolver promptResolver)
    {
        _openAiService = openAiService;
        _promptResolver = promptResolver;
    }

    public async Task<TranslationResponse> TranslateText(
        TranslationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.TextInput))
        {
            throw new ArgumentException("text_input is required.");
        }

        request.Prompt = request.Prompt.Trim().ToLowerInvariant();
        request.CustomPrompt = request.CustomPrompt.Trim();

        if (request.Prompt != PromptResolver.CustomPromptKey)
        {
            request.CustomPrompt = string.Empty;
        }

        var promptBehavior = _promptResolver.Resolve(
            request.Prompt,
            request.CustomPrompt);

        var systemPrompt = PromptTemplates.BuildCorporateTranslatorPrompt(promptBehavior);
        var userPrompt = JsonSerializer.Serialize(new
        {
            text_input = request.TextInput.Trim(),
            prompt = request.Prompt,
            custom_prompt = request.CustomPrompt
        });

        var response = await _openAiService.CreateTranslationResponseAsync(
            systemPrompt,
            userPrompt,
            cancellationToken);

        response.GivenInput = request.TextInput.Trim();
        response.Prompt = request.Prompt;
        response.CustomPrompt = request.CustomPrompt;

        return response;
    }
}
