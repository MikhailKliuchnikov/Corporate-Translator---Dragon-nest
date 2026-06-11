using CorporateTranslator.Api.Models.Auth;
using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Options;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Controllers;

[Route("auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RegistrationOptions _registrationOptions;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IOptions<RegistrationOptions> registrationOptions,
        IConfiguration configuration,
        IWebHostEnvironment webHostEnvironment)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _registrationOptions = registrationOptions.Value;
        _configuration = configuration;
        _webHostEnvironment = webHostEnvironment;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<UserResponse>> Register([FromBody] RegisterRequest request)
    {
        if (!_registrationOptions.Enabled)
        {
            return BadRequest(CreateRegistrationFailure());
        }

        if (_registrationOptions.RequireInviteCode
            && !string.Equals(
                request.InviteCode?.Trim(),
                _registrationOptions.InviteCode,
                StringComparison.Ordinal))
        {
            return BadRequest(CreateRegistrationFailure());
        }

        var now = DateTime.UtcNow;
        var normalizedEmail = request.Email.Trim();

        var user = new ApplicationUser
        {
            Email = normalizedEmail,
            UserName = normalizedEmail,
            DisplayName = request.DisplayName.Trim(),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(CreateRegistrationFailure());
        }

        var token = await GenerateJwtToken(user);
        
        var isDev = _webHostEnvironment.IsDevelopment();
        Response.Cookies.Append("access_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = !isDev,
            SameSite = isDev ? SameSiteMode.Lax : SameSiteMode.None,
            Expires = DateTime.UtcNow.AddHours(1)
        });

        return CreatedAtAction(
            nameof(GetCurrentUser),
            ToUserResponse(user));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null)
        {
            return Unauthorized(new { error = "Invalid email or password." });
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return Unauthorized(new { error = "Invalid email or password." });
        }

        user.LastLoginAtUtc = DateTime.UtcNow;
        user.UpdatedAtUtc = user.LastLoginAtUtc.Value;
        await _userManager.UpdateAsync(user);

        var token = await GenerateJwtToken(user);

        var isDev = _webHostEnvironment.IsDevelopment();
        Response.Cookies.Append("access_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = !isDev,
            SameSite = isDev ? SameSiteMode.Lax : SameSiteMode.None,
            Expires = DateTime.UtcNow.AddHours(1)
        });

        return Ok(new
        {
            tokenType = "Bearer",
            accessToken = token,
            publicKey = "", // Optional placeholder to preserve standard payload shape if any client expects it
            expiresIn = 3600
        });
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public IActionResult Logout()
    {
        var isDev = _webHostEnvironment.IsDevelopment();
        Response.Cookies.Delete("access_token", new CookieOptions
        {
            HttpOnly = true,
            Secure = !isDev,
            SameSite = isDev ? SameSiteMode.Lax : SameSiteMode.None
        });
        return Ok(new { message = "Logged out successfully." });
    }

    [HttpPost("google")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.IdToken))
        {
            return BadRequest(new { error = "Google ID token is required." });
        }

        try
        {
            GoogleJsonWebSignature.Payload payload;
            try
            {
                var googleSettings = new GoogleJsonWebSignature.ValidationSettings();
                var googleClientId = _configuration["Google:ClientId"];
                if (!string.IsNullOrWhiteSpace(googleClientId))
                {
                    googleSettings.Audience = new[] { googleClientId };
                }
                
                payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, googleSettings);
            }
            catch (InvalidJwtException)
            {
                payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken);
            }

            if (payload == null || string.IsNullOrWhiteSpace(payload.Email))
            {
                return BadRequest(new { error = "Invalid Google ID token payload." });
            }

            var email = payload.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                if (!_registrationOptions.Enabled)
                {
                    return BadRequest(new { error = "Registration is currently disabled." });
                }

                var now = DateTime.UtcNow;
                user = new ApplicationUser
                {
                    Email = email,
                    UserName = email,
                    DisplayName = (payload.Name ?? email).Trim(),
                    EmailConfirmed = true,
                    CreatedAtUtc = now,
                    UpdatedAtUtc = now
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    return BadRequest(new { error = "Failed to register user from Google account." });
                }
            }

            user.LastLoginAtUtc = DateTime.UtcNow;
            user.UpdatedAtUtc = user.LastLoginAtUtc.Value;
            await _userManager.UpdateAsync(user);

            var token = await GenerateJwtToken(user);

            var isDev = _webHostEnvironment.IsDevelopment();
            Response.Cookies.Append("access_token", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = !isDev,
                SameSite = isDev ? SameSiteMode.Lax : SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(1)
            });

            return Ok(new
            {
                tokenType = "Bearer",
                accessToken = token,
                expiresIn = 3600
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = $"Google Sign-in failed: {ex.Message}" });
        }
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new { error = "Authentication is required." });
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return Unauthorized(new { error = "Authentication is required." });
        }

        return Ok(ToUserResponse(user));
    }

    private async Task<string> GenerateJwtToken(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        
        var jwtSection = _configuration.GetSection("Jwt");
        var secret = jwtSection["Secret"] ?? "SuperSecretKeyForCorporateTranslatorThatIsAtLeast256BitsLong!!";
        var issuer = jwtSection["Issuer"] ?? "CorporateTranslator";
        var audience = jwtSection["Audience"] ?? "CorporateTranslatorUsers";
        var expiryMinutes = double.Parse(jwtSection["ExpiryMinutes"] ?? "60");

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(secret);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Name, user.UserName ?? "")
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(expiryMinutes),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private static UserResponse ToUserResponse(ApplicationUser user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName
        };
    }

    private static object CreateRegistrationFailure()
    {
        return new
        {
            error = "Registration failed.",
            errors = new Dictionary<string, string[]>
            {
                ["registration"] = ["Registration could not be completed."]
            }
        };
    }
}

public class GoogleLoginRequest
{
    [JsonPropertyName("id_token")]
    public string IdToken { get; set; } = string.Empty;
}
