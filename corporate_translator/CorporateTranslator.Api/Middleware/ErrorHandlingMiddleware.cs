using System.Net;
using System.Text.Json;

namespace CorporateTranslator.Api.Middleware;

public class ErrorHandlingMiddleware
{   
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger
    )
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch(ArgumentException ex)
        {
            await WriteErrorResponseAsync(
                context,
                HttpStatusCode.BadRequest,
                ex.Message
            );
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Unhandled API exception");
            await WriteErrorResponseAsync(
                context,
                HttpStatusCode.InternalServerError,
                "Something went wrong"
            );
        }
    }
    private static async Task WriteErrorResponseAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var response = JsonSerializer.Serialize(new
        {
            error = message
        });

        await context.Response.WriteAsync(response);
    }
}
