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
            context.Items[UsageTelemetryMiddleware.ErrorCategoryItemKey] = "validation_or_business_error";

            await WriteErrorResponseAsync(
                context,
                HttpStatusCode.BadRequest,
                ex.Message
            );
        }
        catch(OperationCanceledException ex)
        {
            context.Items[UsageTelemetryMiddleware.ErrorCategoryItemKey] = "timeout_or_cancelled";
            _logger.LogError(ex, "Request was cancelled or timed out");

            await WriteErrorResponseAsync(
                context,
                HttpStatusCode.InternalServerError,
                "Something went wrong"
            );
        }
        catch(Exception ex)
        {
            context.Items[UsageTelemetryMiddleware.ErrorCategoryItemKey] = CategorizeException(ex);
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

    private static string CategorizeException(Exception exception)
    {
        var type = exception.GetType();
        var namespaceName = type.Namespace ?? string.Empty;

        if (exception is InvalidOperationException
            && exception.Message.Contains("OpenAI returned", StringComparison.OrdinalIgnoreCase))
        {
            return "invalid_openai_response";
        }

        if (namespaceName.Contains("OpenAI", StringComparison.OrdinalIgnoreCase)
            || namespaceName.Contains("ClientModel", StringComparison.OrdinalIgnoreCase))
        {
            return "openai_failure";
        }

        return "unhandled_error";
    }
}
