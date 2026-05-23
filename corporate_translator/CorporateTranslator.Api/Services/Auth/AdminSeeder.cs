using CorporateTranslator.Api.Models.Auth;
using CorporateTranslator.Api.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CorporateTranslator.Api.Services.Auth;

public class AdminSeeder : IAdminSeeder
{
    public const string AdminRoleName = "Admin";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IOptions<AdminSeedOptions> _options;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<AdminSeedOptions> options,
        ILogger<AdminSeeder> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _options = options;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var options = _options.Value;

        if (!options.Enabled)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(options.Email))
        {
            throw new InvalidOperationException("AdminSeed:Email is required when admin seed is enabled.");
        }

        if (!await _roleManager.RoleExistsAsync(AdminRoleName))
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole(AdminRoleName));

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create {AdminRoleName} role: {FormatIdentityErrors(roleResult)}");
            }
        }

        var email = options.Email.Trim();
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            if (string.IsNullOrWhiteSpace(options.Password))
            {
                throw new InvalidOperationException("AdminSeed:Password is required when creating a new admin user.");
            }

            var now = DateTime.UtcNow;
            user = new ApplicationUser
            {
                Email = email,
                UserName = email,
                DisplayName = string.IsNullOrWhiteSpace(options.DisplayName)
                    ? email
                    : options.DisplayName.Trim(),
                EmailConfirmed = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };

            var createResult = await _userManager.CreateAsync(user, options.Password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create admin user: {FormatIdentityErrors(createResult)}");
            }

            _logger.LogInformation("Seeded admin user {Email}.", email);
        }

        if (!await _userManager.IsInRoleAsync(user, AdminRoleName))
        {
            var roleResult = await _userManager.AddToRoleAsync(user, AdminRoleName);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to add admin user to {AdminRoleName} role: {FormatIdentityErrors(roleResult)}");
            }
        }
    }

    private static string FormatIdentityErrors(IdentityResult result)
    {
        return string.Join("; ", result.Errors.Select(error => error.Description));
    }
}
