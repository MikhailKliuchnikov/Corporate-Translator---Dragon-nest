using System.ComponentModel.DataAnnotations;

namespace CorporateTranslator.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class AllowedClientAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        if (value is not string client || string.IsNullOrWhiteSpace(client))
        {
            return false;
        }

        return RequestValidation.AllowedClients.Contains(
            client.Trim(),
            StringComparer.OrdinalIgnoreCase);
    }
}
