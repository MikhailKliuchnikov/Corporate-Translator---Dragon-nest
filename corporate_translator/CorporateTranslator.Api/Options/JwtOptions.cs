using System.Text;

namespace CorporateTranslator.Api.Options;

public class JwtOptions
{
    public const int MinimumSecretBytes = 32;

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "CorporateTranslator";
    public string Audience { get; set; } = "CorporateTranslatorUsers";
    public double ExpiryMinutes { get; set; } = 60;

    public bool HasStrongSecret =>
        !string.IsNullOrWhiteSpace(Secret)
        && Encoding.UTF8.GetByteCount(Secret) >= MinimumSecretBytes;
}
