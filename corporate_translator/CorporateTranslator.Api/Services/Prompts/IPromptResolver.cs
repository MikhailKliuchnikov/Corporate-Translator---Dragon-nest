namespace CorporateTranslator.Api.Services.Prompts;

public interface IPromptResolver
{
    string Resolve(string prompt, string customPrompt);
    IReadOnlyCollection<PromptDefinition> GetPromptDefinitions();
}
