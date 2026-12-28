using CorporateTranslator.Api.Data;
using CorporateTranslator.Api.Middleware;
using CorporateTranslator.Api.Models.Auth;
using CorporateTranslator.Api.Options;
using CorporateTranslator.Api.RateLimiting;
using CorporateTranslator.Api.Services.Auth;
using CorporateTranslator.Api.Services.Chat;
using CorporateTranslator.Api.Services.OpenAI;
using CorporateTranslator.Api.Services.Prompts;
using CorporateTranslator.Api.Services.Translation;
using CorporateTranslator.Api.Services.Voice;
using CorporateTranslator.Api.Swagger;
using CorporateTranslator.Api.Telemetry;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Configuration.AddJsonFile(
            "appsettings.Local.json",
            optional: true,
            reloadOnChange: true);

        builder.Services
            .AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                    new BadRequestObjectResult(new
                    {
                        error = "Validation failed.",
                        errors = BuildValidationErrors(context.ModelState)
                    });
            });

        builder.Services.Configure<OpenAiOptions>(
            builder.Configuration.GetSection("OpenAI"));
        builder.Services.Configure<RateLimitOptions>(
            builder.Configuration.GetSection("RateLimiting"));
        builder.Services.Configure<AdminSeedOptions>(
            builder.Configuration.GetSection("AdminSeed"));
        builder.Services.Configure<RegistrationOptions>(
            builder.Configuration.GetSection("Registration"));
        builder.Services.Configure<SwaggerOptions>(
            builder.Configuration.GetSection("Swagger"));
        builder.Services
            .AddOptions<JwtOptions>()
            .Bind(builder.Configuration.GetSection("Jwt"))
            .Validate(
                options => options.HasStrongSecret,
                $"Jwt:Secret must be set to at least {JwtOptions.MinimumSecretBytes} bytes.")
            .ValidateOnStart();

        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.ForwardLimit = 1;
        });

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
        });

        builder.Services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        builder.Services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer();

        builder.Services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // 1. Check cookies first
                        if (context.Request.Cookies.TryGetValue("access_token", out var cookieToken))
                        {
                            context.Token = cookieToken;
                        }
                        // 2. Fall back to Authorization Header
                        else
                        {
                            var authorization = context.Request.Headers.Authorization.ToString();
                            if (!string.IsNullOrEmpty(authorization) && authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                            {
                                context.Token = authorization["Bearer ".Length..].Trim();
                            }
                        }
                        return Task.CompletedTask;
                    }
                };
            });

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
        });

        builder.Services.AddRateLimiter(options =>
        {
            var rateLimits = builder.Configuration
                .GetSection("RateLimiting")
                .Get<RateLimitOptions>() ?? new RateLimitOptions();

            options.GlobalLimiter = PartitionedRateLimiter.CreateChained(
                CreateFixedWindowLimiter(
                    IsTextOrChatEndpoint,
                    RateLimitPartitionKeys.UserOrIp,
                    rateLimits.AiRequestsPerMinute,
                    TimeSpan.FromMinutes(1),
                    "ai-minute"),
                CreateFixedWindowLimiter(
                    IsTextOrChatEndpoint,
                    RateLimitPartitionKeys.UserOrIp,
                    rateLimits.AiRequestsPerDay,
                    TimeSpan.FromDays(1),
                    "ai-day"),
                CreateFixedWindowLimiter(
                    IsVoiceEndpoint,
                    RateLimitPartitionKeys.UserOrIp,
                    rateLimits.VoiceRequestsPerMinute,
                    TimeSpan.FromMinutes(1),
                    "voice-minute"),
                CreateFixedWindowLimiter(
                    IsVoiceEndpoint,
                    RateLimitPartitionKeys.UserOrIp,
                    rateLimits.VoiceRequestsPerDay,
                    TimeSpan.FromDays(1),
                    "voice-day"),
                CreateFixedWindowLimiter(
                    IsAuthEndpoint,
                    RateLimitPartitionKeys.Ip,
                    rateLimits.AuthRequestsPerMinute,
                    TimeSpan.FromMinutes(1),
                    "auth-minute"),
                CreateFixedWindowLimiter(
                    IsPublicReadEndpoint,
                    RateLimitPartitionKeys.Ip,
                    rateLimits.PublicRequestsPerMinute,
                    TimeSpan.FromMinutes(1),
                    "public-minute"));

            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Items[UsageTelemetryMiddleware.ErrorCategoryItemKey] = "rate_limited";
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "application/json";

                await context.HttpContext.Response.WriteAsync(
                    JsonSerializer.Serialize(new { error = "Rate limit exceeded." }),
                    token);
            };
        });

        builder.Services.AddScoped<IOpenAiService, OpenAiService>();
        builder.Services.AddScoped<IPromptResolver, PromptResolver>();
        builder.Services.AddScoped<ITranslationService, TranslationService>();
        builder.Services.AddScoped<IVoiceService, VoiceService>();
        builder.Services.AddScoped<IChatService, ChatService>();
        builder.Services.AddScoped<IUsageEventRecorder, UsageEventRecorder>();
        builder.Services.AddScoped<IAdminSeeder, AdminSeeder>();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("FrontendCors", policy =>
            {
                var defaultOrigins = new[]
                {
                    "http://localhost:5173",
                    "https://corp-translator-web-4861.web.app"
                };

                var configuredOrigins = builder.Configuration
                    .GetSection("AllowedOrigins")
                    .Get<string[]>() ?? [];

                var allowedOrigins = defaultOrigins
                    .Concat(configuredOrigins)
                    .Where(origin => !string.IsNullOrWhiteSpace(origin))
                    .Select(origin => origin.Trim().TrimEnd('/'))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();

                policy
                    .WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT bearer token",
                In = ParameterLocation.Header,
                Description = "Enter the bearer token returned from /auth/login."
            });

            options.OperationFilter<AuthorizeOperationFilter>();
        });

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // The tests use an in-memory database, which has no migrations.
            if (dbContext.Database.IsRelational())
            {
                dbContext.Database.Migrate();
            }

            var adminSeeder = scope.ServiceProvider.GetRequiredService<IAdminSeeder>();
            adminSeeder.SeedAsync().GetAwaiter().GetResult();
        }

        app.UseForwardedHeaders();

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseCors("FrontendCors");

        app.UseAuthentication();
        app.UseMiddleware<UsageTelemetryMiddleware>();
        app.UseMiddleware<ErrorHandlingMiddleware>();

        var swaggerOptions = app.Configuration
            .GetSection("Swagger")
            .Get<SwaggerOptions>() ?? new SwaggerOptions();

        if (app.Environment.IsDevelopment() || swaggerOptions.Enabled)
        {
            app.UseSwagger(options => { });
            app.UseSwaggerUI();
        }

        app.UseRateLimiter();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }

    private static PartitionedRateLimiter<HttpContext> CreateFixedWindowLimiter(
        Func<HttpContext, bool> applies,
        Func<HttpContext, string> partitionKey,
        int permitLimit,
        TimeSpan window,
        string suffix)
    {
        return PartitionedRateLimiter.Create<HttpContext, string>(context =>
        {
            if (!applies(context))
            {
                return RateLimitPartition.GetNoLimiter($"none:{suffix}");
            }

            return RateLimitPartition.GetFixedWindowLimiter(
                $"{partitionKey(context)}:{suffix}",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = Math.Max(permitLimit, 1),
                    Window = window,
                    QueueLimit = 0,
                    AutoReplenishment = true
                });
        });
    }

    private static bool IsTextOrChatEndpoint(HttpContext context)
    {
        var path = NormalizePath(context);

        return path is "translate" or "api/v1/translate" or "chat";
    }

    private static bool IsVoiceEndpoint(HttpContext context)
    {
        var path = NormalizePath(context);

        return path is "voice" or "api/v1/voice";
    }

    private static bool IsAuthEndpoint(HttpContext context)
    {
        return NormalizePath(context).StartsWith("auth/", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsPublicReadEndpoint(HttpContext context)
    {
        if (!HttpMethods.IsGet(context.Request.Method))
        {
            return false;
        }

        var path = NormalizePath(context);

        return path is "health" or "api/v1/health" or "capabilities" or "api/v1/capabilities"
            || path.StartsWith("swagger", StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizePath(HttpContext context)
    {
        return context.Request.Path.Value?.Trim('/').ToLowerInvariant() ?? string.Empty;
    }

    private static Dictionary<string, string[]> BuildValidationErrors(ModelStateDictionary modelState)
    {
        return modelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .GroupBy(entry => ToPublicFieldName(entry.Key))
            .ToDictionary(
                group => group.Key,
                group => group
                    .SelectMany(entry => entry.Value?.Errors ?? [])
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "The field is invalid."
                        : error.ErrorMessage)
                    .Distinct()
                    .ToArray());
    }

    private static string ToPublicFieldName(string modelStateKey)
    {
        if (string.IsNullOrWhiteSpace(modelStateKey))
        {
            return modelStateKey;
        }

        var segments = modelStateKey
            .TrimStart('$', '.')
            .Split('.', StringSplitOptions.RemoveEmptyEntries)
            .Where(segment => !segment.Equals("request", StringComparison.OrdinalIgnoreCase))
            .Select(ToPublicFieldSegment);

        return string.Join('.', segments);
    }

    private static string ToPublicFieldSegment(string segment)
    {
        var bracketIndex = segment.IndexOf('[', StringComparison.Ordinal);
        var propertyName = bracketIndex >= 0 ? segment[..bracketIndex] : segment;
        var suffix = bracketIndex >= 0 ? segment[bracketIndex..] : string.Empty;

        var publicName = propertyName switch
        {
            "" => segment,
            "TextInput" => "text_input",
            "CustomPrompt" => "custom_prompt",
            "AudioFile" => "audioFile",
            "Prompt" => "prompt",
            "Client" => "client",
            "DisplayName" => "display_name",
            "Email" => "email",
            "Password" => "password",
            "InviteCode" => "invite_code",
            "Messages" => "messages",
            "Role" => "role",
            "Content" => "content",
            _ => char.ToLowerInvariant(propertyName[0]) + propertyName[1..]
        };

        return publicName + suffix;
    }
}
