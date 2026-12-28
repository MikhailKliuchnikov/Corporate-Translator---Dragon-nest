using CorporateTranslator.Api.Data;
using CorporateTranslator.Api.Models.Auth;
using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;
using CorporateTranslator.Api.Services.Auth;
using CorporateTranslator.Api.Services.OpenAI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace CorporateTranslator.Api.Tests;

public class ApiBehaviorTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string TestJwtSecret = "test-only-signing-secret-not-used-anywhere-else";

    private readonly WebApplicationFactory<Program> _factory;

    public ApiBehaviorTests(WebApplicationFactory<Program> factory)
    {
        var databaseName = $"auth-tests-{Guid.NewGuid()}";

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection(HighRateLimitConfiguration());
            });

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase(databaseName);
                });

                services.RemoveAll<IOpenAiService>();
                services.AddSingleton<IOpenAiService, StubOpenAiService>();
            });
        });
    }

    [Fact]
    public async Task Translate_InvalidPrompt_ReturnsBadRequest()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "missing_prompt"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Unsupported prompt.", body.GetProperty("error").GetString());
    }

    [Fact]
    public async Task Translate_CustomPromptWithoutText_ReturnsBadRequest()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "custom_prompt",
            CustomPrompt = ""
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "custom_prompt");
    }

    [Fact]
    public async Task Translate_WhitespaceTextInput_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "   ",
            Prompt = "simplify"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "text_input");
    }

    [Fact]
    public async Task Translate_TextInputOverMaxLength_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = new string('a', 20_001),
            Prompt = "simplify"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "text_input");
    }

    [Fact]
    public async Task Translate_TextInputAtMaxLength_IsAccepted()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = new string('a', 20_000),
            Prompt = "simplify"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Translate_CustomPromptOverMaxLength_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "custom_prompt",
            CustomPrompt = new string('a', 1_001)
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "custom_prompt");
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("voice")]
    [InlineData("   ")]
    public async Task Translate_InvalidClient_ReturnsValidationError(string clientValue)
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "simplify",
            Client = clientValue
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "client");
    }

    [Theory]
    [InlineData("website")]
    [InlineData("browser_extension")]
    [InlineData("desktop")]
    public async Task Translate_ValidClient_IsAccepted(string clientValue)
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "simplify",
            Client = clientValue
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Voice_MissingAudioFile_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();
        using var form = new MultipartFormDataContent
        {
            { new StringContent("simplify"), "prompt" }
        };

        var response = await client.PostAsync("/voice", form);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "audioFile");
    }

    [Fact]
    public async Task Chat_EmptyMessages_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/chat", new
        {
            messages = Array.Empty<object>()
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "messages");
    }

    [Fact]
    public async Task Chat_WhitespaceContent_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/chat", new
        {
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = "   "
                }
            }
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "messages[0].content");
    }

    [Fact]
    public async Task Chat_TooManyMessages_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/chat", new
        {
            messages = Enumerable.Range(0, 21)
                .Select(_ => new { role = "user", content = "Hello" })
                .ToArray()
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "messages");
    }

    [Fact]
    public async Task Chat_TotalContentOverMaxLength_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/chat", new
        {
            messages = new[]
            {
                new { role = "user", content = new string('a', 12_001) }
            }
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "messages");
    }

    [Fact]
    public async Task Voice_AudioFileOverMaxBytes_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();
        using var form = CreateVoiceForm(new byte[(10 * 1024 * 1024) + 1], "voice.wav", "audio/wav");

        var response = await client.PostAsync("/voice", form);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "audioFile");
    }

    [Fact]
    public async Task Voice_UnsupportedAudioType_ReturnsValidationError()
    {
        var client = await CreateAuthenticatedClientAsync();
        using var form = CreateVoiceForm([1, 2, 3], "voice.txt", "text/plain");

        var response = await client.PostAsync("/voice", form);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "audioFile");
    }

    [Fact]
    public async Task Capabilities_ReturnsAllPromptKeysIncludingDarkHumour()
    {
        var client = _factory.CreateClient();

        var response = await client.GetFromJsonAsync<JsonElement>("/capabilities");

        var keys = response
            .GetProperty("prompts")
            .EnumerateArray()
            .Select(prompt => prompt.GetProperty("key").GetString())
            .ToArray();

        Assert.Contains("simplify", keys);
        Assert.Contains("formal", keys);
        Assert.Contains("clarify", keys);
        Assert.Contains("translate_sv", keys);
        Assert.Contains("translate_en", keys);
        Assert.Contains("dark_humour", keys);
        Assert.Contains("custom_prompt", keys);
    }

    [Fact]
    public async Task Auth_Register_ReturnsCreatedUser()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/auth/register", new
        {
            email = UniqueEmail(),
            password = "Password1",
            display_name = "Test User"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Test User", body.GetProperty("display_name").GetString());
    }

    [Fact]
    public async Task Auth_RegisterDuplicateEmail_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();
        var email = UniqueEmail();
        var request = new
        {
            email,
            password = "Password1",
            display_name = "Test User"
        };

        var firstResponse = await client.PostAsJsonAsync("/auth/register", request);
        var secondResponse = await client.PostAsJsonAsync("/auth/register", request);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, secondResponse.StatusCode);

        var body = await secondResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Registration failed.", body.GetProperty("error").GetString());
        AssertValidationErrorKeyExists(body, "registration");
    }

    [Fact]
    public async Task Auth_RegisterWithRequiredInviteCode_SucceedsWhenCorrect()
    {
        using var factory = CreateFactory(
            $"registration-invite-success-{Guid.NewGuid()}",
            WithInviteCode("secret-code"),
            new StubOpenAiService());
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/auth/register", new
        {
            email = UniqueEmail(),
            password = "Password1",
            display_name = "Test User",
            invite_code = "secret-code"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("wrong-code")]
    public async Task Auth_RegisterWithRequiredInviteCode_FailsWhenMissingOrWrong(string? inviteCode)
    {
        using var factory = CreateFactory(
            $"registration-invite-failure-{Guid.NewGuid()}",
            WithInviteCode("secret-code"),
            new StubOpenAiService());
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/auth/register", new
        {
            email = UniqueEmail(),
            password = "Password1",
            display_name = "Test User",
            invite_code = inviteCode
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Registration failed.", body.GetProperty("error").GetString());
        AssertValidationErrorKeyExists(body, "registration");
    }

    [Fact]
    public async Task Auth_RegisterInvalidEmail_ReturnsValidationError()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/auth/register", new
        {
            email = "not-an-email",
            password = "Password1",
            display_name = "Test User"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "email");
    }

    [Fact]
    public async Task Auth_RegisterWhitespaceDisplayName_ReturnsValidationError()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/auth/register", new
        {
            email = UniqueEmail(),
            password = "Password1",
            display_name = "   "
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertValidationError(body, "display_name");
    }

    [Fact]
    public async Task Auth_LoginValidCredentials_ReturnsBearerToken()
    {
        var client = _factory.CreateClient();
        var email = await RegisterUserAsync(client);

        var response = await client.PostAsJsonAsync("/auth/login", new
        {
            email,
            password = "Password1"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("accessToken").GetString()));
    }

    [Fact]
    public async Task Auth_LoginWrongPassword_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var email = await RegisterUserAsync(client);

        var response = await client.PostAsJsonAsync("/auth/login", new
        {
            email,
            password = "WrongPassword1"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Auth_RepeatedFailedLoginAttempts_LockAccount()
    {
        var client = _factory.CreateClient();
        var email = await RegisterUserAsync(client);

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var failedResponse = await client.PostAsJsonAsync("/auth/login", new
            {
                email,
                password = "WrongPassword1"
            });

            Assert.Equal(HttpStatusCode.Unauthorized, failedResponse.StatusCode);
        }

        var lockedResponse = await client.PostAsJsonAsync("/auth/login", new
        {
            email,
            password = "Password1"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, lockedResponse.StatusCode);
    }

    [Fact]
    public async Task Auth_MeRequiresAuthentication()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Auth_MeReturnsCurrentUser()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetFromJsonAsync<JsonElement>("/auth/me");

        Assert.Equal("Test User", response.GetProperty("display_name").GetString());
    }

    [Theory]
    [InlineData("/translate")]
    [InlineData("/chat")]
    [InlineData("/voice")]
    public async Task AiEndpoints_RequireAuthentication(string path)
    {
        var client = _factory.CreateClient();

        var response = path switch
        {
            "/voice" => await client.PostAsync(path, new MultipartFormDataContent()),
            _ => await client.PostAsJsonAsync(path, new { })
        };

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/capabilities")]
    [InlineData("/swagger/index.html")]
    public async Task PublicEndpoints_DoNotRequireAuthentication(string path)
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(path);

        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Swagger_DisabledInProductionByDefault()
    {
        using var factory = CreateFactory(
            $"swagger-disabled-{Guid.NewGuid()}",
            HighRateLimitConfiguration(),
            new StubOpenAiService(),
            environment: "Production");
        var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Swagger_CanBeEnabledInProduction()
    {
        var configuration = HighRateLimitConfiguration();
        configuration["Swagger:Enabled"] = "true";
        using var factory = CreateFactory(
            $"swagger-enabled-{Guid.NewGuid()}",
            configuration,
            new StubOpenAiService(),
            environment: "Production");
        var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/index.html");

        Assert.NotEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Cors_AllowsConfiguredOrigin()
    {
        var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.TryAddWithoutValidation("Origin", "https://frontend-corporate-translator.vercel.app");

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values));
        Assert.Contains("https://frontend-corporate-translator.vercel.app", values);
    }

    [Fact]
    public async Task Cors_DoesNotAllowUnexpectedOrigin()
    {
        var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.TryAddWithoutValidation("Origin", "https://evil.example");

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task AllowedHosts_RejectsUnexpectedHostWhenConfigured()
    {
        var configuration = HighRateLimitConfiguration();
        configuration["AllowedHosts"] = "api.example.com";
        using var factory = CreateFactory(
            $"allowed-hosts-{Guid.NewGuid()}",
            configuration,
            new StubOpenAiService(),
            environment: "Production");
        var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Host = "unexpected.example.com";

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AdminUsage_RequiresAuthentication()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/admin/usage/summary");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AdminUsage_RejectsNonAdminUser()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("/admin/usage/summary");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminUsage_AllowsAdminUser()
    {
        var client = await CreateAuthenticatedClientAsync(addAdminRole: true);

        var response = await client.GetAsync("/admin/usage/summary");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UsageTelemetry_SuccessfulTranslateRecordsSafeMetadata()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello corporate world",
            Prompt = "simplify",
            Client = "website"
        });
        response.EnsureSuccessStatusCode();

        await using var scope = _factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var usageEvent = await dbContext.UsageEvents
            .Where(item => item.Endpoint == "translate")
            .OrderByDescending(item => item.Id)
            .FirstAsync();

        Assert.Equal("simplify", usageEvent.PromptKey);
        Assert.Equal("website", usageEvent.Client);
        Assert.Equal("Hello corporate world".Length, usageEvent.InputLength);
        Assert.Equal(200, usageEvent.StatusCode);
        Assert.True(usageEvent.Succeeded);
        Assert.NotNull(usageEvent.UserId);
        Assert.Null(usageEvent.ErrorCategory);
    }

    [Fact]
    public async Task UsageTelemetry_FailedValidationRecordsErrorCategory()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = " ",
            Prompt = "simplify",
            Client = "website"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        await using var scope = _factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var usageEvent = await dbContext.UsageEvents
            .Where(item => item.Endpoint == "translate")
            .OrderByDescending(item => item.Id)
            .FirstAsync();

        Assert.Equal(400, usageEvent.StatusCode);
        Assert.Equal("validation_or_business_error", usageEvent.ErrorCategory);
    }

    [Fact]
    public async Task UsageTelemetry_OpenAiFailureRecordsErrorCategory()
    {
        using var factory = CreateFactory(
            $"openai-failure-{Guid.NewGuid()}",
            HighRateLimitConfiguration(),
            new FailingOpenAiService());
        var client = await CreateAuthenticatedClientAsync(factory);

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "simplify",
            Client = "website"
        });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var usageEvent = await dbContext.UsageEvents
            .Where(item => item.Endpoint == "translate")
            .OrderByDescending(item => item.Id)
            .FirstAsync();

        Assert.Equal("invalid_openai_response", usageEvent.ErrorCategory);
    }

    [Fact]
    public async Task UsageTelemetry_OpenAiTimeoutRecordsTimeoutCategory()
    {
        using var factory = CreateFactory(
            $"openai-timeout-{Guid.NewGuid()}",
            HighRateLimitConfiguration(),
            new TimeoutOpenAiService());
        var client = await CreateAuthenticatedClientAsync(factory);

        var response = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "simplify",
            Client = "website"
        });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var usageEvent = await dbContext.UsageEvents
            .Where(item => item.Endpoint == "translate")
            .OrderByDescending(item => item.Id)
            .FirstAsync();

        Assert.Equal("timeout_or_cancelled", usageEvent.ErrorCategory);
    }

    [Fact]
    public async Task RateLimit_AuthenticatedAiRequestsAreLimitedByUser()
    {
        using var factory = CreateFactory(
            $"ai-rate-limit-{Guid.NewGuid()}",
            new Dictionary<string, string?>
            {
                ["RateLimiting:AiRequestsPerMinute"] = "1",
                ["RateLimiting:AiRequestsPerDay"] = "1000",
                ["RateLimiting:AuthRequestsPerMinute"] = "100",
                ["RateLimiting:PublicRequestsPerMinute"] = "100"
            },
            new StubOpenAiService());
        var client = await CreateAuthenticatedClientAsync(factory);

        var firstResponse = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello",
            Prompt = "simplify",
            Client = "website"
        });
        var secondResponse = await client.PostAsJsonAsync("/translate", new TranslationRequest
        {
            TextInput = "Hello again",
            Prompt = "simplify",
            Client = "website"
        });

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal((HttpStatusCode)429, secondResponse.StatusCode);
    }

    [Fact]
    public async Task RateLimit_AuthRequestsAreLimitedByIp()
    {
        using var factory = CreateFactory(
            $"auth-rate-limit-{Guid.NewGuid()}",
            new Dictionary<string, string?>
            {
                ["RateLimiting:AiRequestsPerMinute"] = "100",
                ["RateLimiting:AiRequestsPerDay"] = "1000",
                ["RateLimiting:AuthRequestsPerMinute"] = "1",
                ["RateLimiting:PublicRequestsPerMinute"] = "100"
            },
            new StubOpenAiService());
        var client = factory.CreateClient();

        var firstResponse = await client.PostAsJsonAsync("/auth/register", new
        {
            email = UniqueEmail(),
            password = "Password1",
            display_name = "Test User"
        });
        var secondResponse = await client.PostAsJsonAsync("/auth/register", new
        {
            email = UniqueEmail(),
            password = "Password1",
            display_name = "Test User"
        });

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal((HttpStatusCode)429, secondResponse.StatusCode);
    }

    [Fact]
    public async Task RateLimit_UsesForwardedIpHeader()
    {
        using var factory = CreateFactory(
            $"forwarded-rate-limit-{Guid.NewGuid()}",
            new Dictionary<string, string?>
            {
                ["RateLimiting:AiRequestsPerMinute"] = "100",
                ["RateLimiting:AiRequestsPerDay"] = "1000",
                ["RateLimiting:VoiceRequestsPerMinute"] = "100",
                ["RateLimiting:VoiceRequestsPerDay"] = "1000",
                ["RateLimiting:AuthRequestsPerMinute"] = "1",
                ["RateLimiting:PublicRequestsPerMinute"] = "100"
            },
            new StubOpenAiService());
        var client = factory.CreateClient();

        using var firstRequest = CreateRegisterRequestWithForwardedIp("203.0.113.10");
        using var secondRequest = CreateRegisterRequestWithForwardedIp("203.0.113.11");

        var firstResponse = await client.SendAsync(firstRequest);
        var secondResponse = await client.SendAsync(secondRequest);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);
    }

    [Fact]
    public async Task RateLimit_VoiceRequestsAreLimitedSeparately()
    {
        using var factory = CreateFactory(
            $"voice-rate-limit-{Guid.NewGuid()}",
            new Dictionary<string, string?>
            {
                ["RateLimiting:AiRequestsPerMinute"] = "100",
                ["RateLimiting:AiRequestsPerDay"] = "1000",
                ["RateLimiting:VoiceRequestsPerMinute"] = "1",
                ["RateLimiting:VoiceRequestsPerDay"] = "1000",
                ["RateLimiting:AuthRequestsPerMinute"] = "100",
                ["RateLimiting:PublicRequestsPerMinute"] = "100"
            },
            new StubOpenAiService());
        var client = await CreateAuthenticatedClientAsync(factory);

        using var firstForm = CreateVoiceForm([1, 2, 3], "voice.wav", "audio/wav");
        using var secondForm = CreateVoiceForm([1, 2, 3], "voice.wav", "audio/wav");

        var firstResponse = await client.PostAsync("/voice", firstForm);
        var secondResponse = await client.PostAsync("/voice", secondForm);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal((HttpStatusCode)429, secondResponse.StatusCode);
    }

    [Fact]
    public async Task AdminSeed_DisabledCreatesNoAdmin()
    {
        using var factory = CreateFactory(
            $"admin-seed-disabled-{Guid.NewGuid()}",
            HighRateLimitConfiguration(),
            new StubOpenAiService());

        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        Assert.Null(await userManager.FindByEmailAsync("admin@example.com"));
        Assert.False(await roleManager.RoleExistsAsync("Admin"));
    }

    [Fact]
    public async Task AdminSeed_EnabledCreatesAdminUserAndRole()
    {
        var email = UniqueEmail();
        using var factory = CreateFactory(
            $"admin-seed-enabled-{Guid.NewGuid()}",
            WithAdminSeed(email, "Password1", "Mikhail"),
            new StubOpenAiService());

        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);
        Assert.True(await roleManager.RoleExistsAsync("Admin"));
        Assert.True(await userManager.IsInRoleAsync(user!, "Admin"));
        Assert.True(user!.EmailConfirmed);
        Assert.Equal("Mikhail", user.DisplayName);
    }

    [Fact]
    public async Task AdminSeed_ExistingAdminUserPasswordIsNotReset()
    {
        var email = UniqueEmail();
        using var factory = CreateFactory(
            $"admin-seed-existing-password-{Guid.NewGuid()}",
            WithAdminSeed(email, "Password1", "Mikhail"),
            new StubOpenAiService());

        await using var scope = factory.Services.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IAdminSeeder>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await seeder.SeedAsync();

        var user = await userManager.FindByEmailAsync(email)
            ?? throw new InvalidOperationException("Seeded admin was not found.");

        Assert.True(await userManager.CheckPasswordAsync(user, "Password1"));
        Assert.False(await userManager.CheckPasswordAsync(user, "DifferentPassword1"));
    }

    [Fact]
    public async Task AdminSeed_ExistingConfiguredUserIsAddedToAdminRole()
    {
        var email = UniqueEmail();
        using var factory = CreateFactory(
            $"admin-seed-existing-user-{Guid.NewGuid()}",
            WithAdminSeed(email, "Password1", "Mikhail"),
            new StubOpenAiService());

        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(email)
            ?? throw new InvalidOperationException("Seeded admin was not found.");
        await userManager.RemoveFromRoleAsync(user, "Admin");

        var seeder = scope.ServiceProvider.GetRequiredService<IAdminSeeder>();
        await seeder.SeedAsync();

        Assert.True(await userManager.IsInRoleAsync(user, "Admin"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("too-short")]
    public void Startup_FailsWithoutStrongJwtSecret(string secret)
    {
        var configuration = HighRateLimitConfiguration();
        configuration["Jwt:Secret"] = secret;
        using var factory = CreateFactory(
            $"jwt-secret-{Guid.NewGuid()}", configuration, new StubOpenAiService());

        var exception = Record.Exception(() => factory.CreateClient());

        Assert.NotNull(exception);
        Assert.Contains("Jwt:Secret", exception.ToString());
    }

    [Fact]
    public async Task Auth_GoogleLoginWithoutClientId_IsRejected()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync(
            "/auth/google", new { id_token = "any-token" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("not configured", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Auth_GoogleLoginWithInvalidToken_ReturnsUnauthorized()
    {
        var configuration = HighRateLimitConfiguration();
        configuration["Google:ClientId"] = "test-client-id";
        using var factory = CreateFactory(
            $"google-invalid-{Guid.NewGuid()}", configuration, new StubOpenAiService());

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/auth/google", new { id_token = "not-a-google-token" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private sealed class StubOpenAiService : IOpenAiService
    {
        public Task<TranslationResponse> CreateTranslationResponseAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new TranslationResponse
            {
                Output = "translated"
            });
        }

        public Task<ChatResponse> CreateChatResponseAsync(
            IEnumerable<ChatMessageDTO> messages,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new ChatResponse
            {
                Reply = "chat"
            });
        }

        public Task<TranscriptionResponse> TranscribeAudioAsync(
            IFormFile audioFile,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new TranscriptionResponse
            {
                Transcript = "transcript"
            });
        }
    }

    private sealed class FailingOpenAiService : IOpenAiService
    {
        public Task<TranslationResponse> CreateTranslationResponseAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("OpenAI returned an invalid translation response.");
        }

        public Task<ChatResponse> CreateChatResponseAsync(
            IEnumerable<ChatMessageDTO> messages,
            CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("OpenAI returned an empty response.");
        }

        public Task<TranscriptionResponse> TranscribeAudioAsync(
            IFormFile audioFile,
            CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("OpenAI returned an empty response.");
        }
    }

    private sealed class TimeoutOpenAiService : IOpenAiService
    {
        public Task<TranslationResponse> CreateTranslationResponseAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken = default)
        {
            throw new OperationCanceledException("The OpenAI request timed out.", cancellationToken);
        }

        public Task<ChatResponse> CreateChatResponseAsync(
            IEnumerable<ChatMessageDTO> messages,
            CancellationToken cancellationToken = default)
        {
            throw new OperationCanceledException("The OpenAI request timed out.", cancellationToken);
        }

        public Task<TranscriptionResponse> TranscribeAudioAsync(
            IFormFile audioFile,
            CancellationToken cancellationToken = default)
        {
            throw new OperationCanceledException("The OpenAI request timed out.", cancellationToken);
        }
    }

    private static void AssertValidationError(JsonElement body, string fieldName)
    {
        Assert.Equal("Validation failed.", body.GetProperty("error").GetString());
        AssertValidationErrorKeyExists(body, fieldName);
    }

    private static void AssertValidationErrorKeyExists(JsonElement body, string fieldName)
    {
        Assert.True(
            body.GetProperty("errors").TryGetProperty(fieldName, out var errors),
            $"Expected validation error for '{fieldName}'. Response: {body}");
        Assert.NotEmpty(errors.EnumerateArray());
    }

    private Task<HttpClient> CreateAuthenticatedClientAsync(bool addAdminRole = false)
    {
        return CreateAuthenticatedClientAsync(_factory, addAdminRole);
    }

    private static async Task<HttpClient> CreateAuthenticatedClientAsync(
        WebApplicationFactory<Program> factory,
        bool addAdminRole = false)
    {
        var client = factory.CreateClient();
        var email = await RegisterUserAsync(client);

        if (addAdminRole)
        {
            await AddAdminRoleAsync(factory, email);
        }

        var loginResponse = await client.PostAsJsonAsync("/auth/login", new
        {
            email,
            password = "Password1"
        });
        loginResponse.EnsureSuccessStatusCode();

        var loginBody = await loginResponse.Content.ReadFromJsonAsync<JsonElement>();
        var accessToken = loginBody.GetProperty("accessToken").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        return client;
    }

    private static async Task AddAdminRoleAsync(WebApplicationFactory<Program> factory, string email)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        var user = await userManager.FindByEmailAsync(email)
            ?? throw new InvalidOperationException("Test user was not found.");

        await userManager.AddToRoleAsync(user, "Admin");
    }

    private static async Task<string> RegisterUserAsync(HttpClient client)
    {
        var email = UniqueEmail();
        var response = await client.PostAsJsonAsync("/auth/register", new
        {
            email,
            password = "Password1",
            display_name = "Test User"
        });
        response.EnsureSuccessStatusCode();

        return email;
    }

    private static string UniqueEmail()
    {
        return $"test-{Guid.NewGuid():N}@example.com";
    }

    private static WebApplicationFactory<Program> CreateFactory(
        string databaseName,
        Dictionary<string, string?> rateLimits,
        IOpenAiService openAiService,
        string? environment = null)
    {
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            if (environment is not null)
            {
                builder.UseEnvironment(environment);
            }

            builder.ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?> { ["Jwt:Secret"] = TestJwtSecret });
                configuration.AddInMemoryCollection(rateLimits);
            });

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase(databaseName);
                });

                services.RemoveAll<IOpenAiService>();
                services.AddSingleton(openAiService);
            });
        });
    }

    private static Dictionary<string, string?> HighRateLimitConfiguration()
    {
        return new Dictionary<string, string?>
        {
            ["Jwt:Secret"] = TestJwtSecret,
            ["RateLimiting:AiRequestsPerMinute"] = "10000",
            ["RateLimiting:AiRequestsPerDay"] = "10000",
            ["RateLimiting:VoiceRequestsPerMinute"] = "10000",
            ["RateLimiting:VoiceRequestsPerDay"] = "10000",
            ["RateLimiting:AuthRequestsPerMinute"] = "10000",
            ["RateLimiting:PublicRequestsPerMinute"] = "10000"
        };
    }

    private static Dictionary<string, string?> WithAdminSeed(
        string email,
        string password,
        string displayName)
    {
        var configuration = HighRateLimitConfiguration();
        configuration["AdminSeed:Enabled"] = "true";
        configuration["AdminSeed:Email"] = email;
        configuration["AdminSeed:Password"] = password;
        configuration["AdminSeed:DisplayName"] = displayName;
        return configuration;
    }

    private static Dictionary<string, string?> WithInviteCode(string inviteCode)
    {
        var configuration = HighRateLimitConfiguration();
        configuration["Registration:Enabled"] = "true";
        configuration["Registration:RequireInviteCode"] = "true";
        configuration["Registration:InviteCode"] = inviteCode;
        return configuration;
    }

    private static MultipartFormDataContent CreateVoiceForm(
        byte[] bytes,
        string fileName,
        string contentType)
    {
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        return new MultipartFormDataContent
        {
            { fileContent, "audioFile", fileName },
            { new StringContent("simplify"), "prompt" }
        };
    }

    private static HttpRequestMessage CreateRegisterRequestWithForwardedIp(string forwardedIp)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/auth/register")
        {
            Content = JsonContent.Create(new
            {
                email = UniqueEmail(),
                password = "Password1",
                display_name = "Test User"
            })
        };

        request.Headers.TryAddWithoutValidation("X-Forwarded-For", forwardedIp);
        request.Headers.TryAddWithoutValidation("X-Forwarded-Proto", "https");

        return request;
    }
}
