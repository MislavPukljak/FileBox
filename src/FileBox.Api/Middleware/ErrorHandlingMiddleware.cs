using System.Text.Json;
using FileBox.Domain.Exceptions;

namespace FileBox.Api.Middleware;

/// <summary>
/// Middleware that provides global exception handling for the API.
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="ErrorHandlingMiddleware"/>
    /// </summary>
    /// <param name="next">The next middleware in the request pipeline</param>
    /// <param name="logger">The logger instance for recording error information</param>
    /// <param name="environment">The hosting environment information used to determine if detailed error information should be exposed</param>
    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    /// <summary>
    /// Invokes the middleware to process the HTTP request
    /// </summary>
    /// <param name="context">The HTTP context for the current request</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.TraceIdentifier;

        var (statusCode, message) = exception switch
        {
            FileBoxException fbEx => (fbEx.StatusCode, fbEx.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };
        
        _logger.LogError(
            exception,
            $"Error occurred. CorrelationId: {correlationId}, StatusCode: {statusCode}, Message: {message}");

        var errorResponse = new ErrorResponse
        {
            Message = message,
            StatusCode = statusCode,
            CorrelationId = correlationId,
            Timestamp = DateTime.UtcNow,
            Details = _environment.IsDevelopment() ? exception.StackTrace : null
        };
        
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var json = JsonSerializer.Serialize(
            errorResponse,
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
        
        await context.Response.WriteAsync(json);
    }
}