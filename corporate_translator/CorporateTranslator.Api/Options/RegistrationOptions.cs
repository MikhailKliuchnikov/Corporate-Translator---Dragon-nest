namespace CorporateTranslator.Api.Options;

public class RegistrationOptions
{
    public bool Enabled { get; set; } = true;
    public bool RequireInviteCode { get; set; }
    public string InviteCode { get; set; } = string.Empty;
}
