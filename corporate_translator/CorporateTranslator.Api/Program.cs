using CorporateTranslator.Api.Middleware;
using CorporateTranslator.Api.Options;
using CorporateTranslator.Api.Services.Chat;
using CorporateTranslator.Api.Services.OpenAI;
using CorporateTranslator.Api.Services.Prompts;
using CorporateTranslator.Api.Services.Translation;
using CorporateTranslator.Api.Services.Voice;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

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

        builder.Services.AddScoped<IOpenAiService, OpenAiService>();
        builder.Services.AddScoped<IPromptResolver, PromptResolver>();
        builder.Services.AddScoped<ITranslationService, TranslationService>();
        builder.Services.AddScoped<IVoiceService, VoiceService>();
        builder.Services.AddScoped<IChatService, ChatService>();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("FrontendCors", policy =>
            {
                var defaultOrigins = new[]
                {
                    "http://localhost:5173",
                    "https://frontend-corporate-translator.vercel.app"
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
                    .AllowAnyMethod();
            });
        });

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        app.UseMiddleware<ErrorHandlingMiddleware>();

        app.UseSwagger(options => { });
        app.UseSwaggerUI();

        app.UseHttpsRedirection();

        app.UseCors("FrontendCors");

        app.MapControllers();

        app.Run();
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
            "Messages" => "messages",
            "Role" => "role",
            "Content" => "content",
            _ => char.ToLowerInvariant(propertyName[0]) + propertyName[1..]
        };

        return publicName + suffix;
    }
}
