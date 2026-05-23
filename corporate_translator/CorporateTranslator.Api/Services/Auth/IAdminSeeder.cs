namespace CorporateTranslator.Api.Services.Auth;

public interface IAdminSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
