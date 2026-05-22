using System.ComponentModel.DataAnnotations;

namespace CorporateTranslator.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NotWhiteSpaceAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is null || value is string text && !string.IsNullOrWhiteSpace(text);
    }
}
