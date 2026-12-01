using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Diagnostics;
using TODOs.Models.DOTs;

namespace TODOs.API.src.Middleware;

public class ExceptionHandler(ILogger<ExceptionHandler> logger, IHostEnvironment env) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted) return false;

        var (statusCode, message) = exception switch
        {
            BadHttpRequestException badReq => (400, string.IsNullOrWhiteSpace(badReq.Message) ? "Invalid request." : badReq.Message),

            ValidationException valEx => (400, string.IsNullOrWhiteSpace(valEx.Message) ? "Validation failed." : valEx.Message),

            _ => (500, env.IsDevelopment() ? exception.Message : "An unexpected error occurred while processing the request.")
        };

        if (statusCode >= 500)
            logger.LogError(exception, "Unhandled exception on {Path}.", httpContext.Request.Path);
        else
            logger.LogWarning(exception, "Client error ({StatusCode}) on {Path}.", statusCode, httpContext.Request.Path);


        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/json";
        await httpContext.Response.WriteAsJsonAsync(new ErrorResponseDto { Message = message }, cancellationToken);

        return true; // error handled
    }
}