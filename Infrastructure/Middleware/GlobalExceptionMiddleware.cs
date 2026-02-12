namespace MatchDayHub.Infrastructure.Middleware;

using MatchDayHub.Presentation.Models;
using System.Net;

/// <summary>
/// Middleware global para manejo de excepciones
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception has occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse
        {
            TraceId = context.TraceIdentifier,
            Timestamp = DateTime.UtcNow
        };

        switch (exception)
        {
            case ArgumentNullException argNullEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Code = "ARGUMENT_NULL";
                response.Message = argNullEx.ParamName != null 
                    ? $"El parámetro '{argNullEx.ParamName}' no puede ser nulo"
                    : "Un parámetro requerido no puede ser nulo";
                break;

            case ArgumentException argEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Code = "ARGUMENT_INVALID";
                response.Message = argEx.Message;
                break;

            case KeyNotFoundException keyNotFoundEx:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                response.Code = "RESOURCE_NOT_FOUND";
                response.Message = keyNotFoundEx.Message;
                break;

            case InvalidOperationException invalidOpEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Code = "INVALID_OPERATION";
                response.Message = invalidOpEx.Message;
                break;

            case UnauthorizedAccessException unauthorizedEx:
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                response.Code = "UNAUTHORIZED";
                response.Message = unauthorizedEx.Message;
                break;

            default:
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response.Code = "INTERNAL_SERVER_ERROR";
                response.Message = "Ocurrió un error interno en el servidor. Por favor, intente más tarde.";
                break;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}
