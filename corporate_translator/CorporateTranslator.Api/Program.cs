using CorporateTranslator.Api.Middleware;
using CorporateTranslator.Api.Options;
using CorporateTranslator.Api.Services.Chat;
using CorporateTranslator.Api.Services.OpenAI;
using CorporateTranslator.Api.Services.Translation;
using CorporateTranslator.Api.Services.Voice;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.Configure<OpenAiOptions>(
            builder.Configuration.GetSection("OpenAI"));

        builder.Services.AddScoped<IOpenAiService, OpenAiService>();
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
}
