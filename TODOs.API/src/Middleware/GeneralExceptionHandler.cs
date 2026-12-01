using Microsoft.AspNetCore.Diagnostics;
using TODOs.Models.DOTs;

namespace TODOs.API.src.Middleware;


public sealed class GeneralExceptionHandler(ILogger<GeneralExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted) return false;

        if (exception is not BadHttpRequestException badReq) return false; // مربوط به این هندلر نیست؛ بفرست به هندلر بعدی


        logger.LogWarning(badReq, "Bad request on {Path}.", httpContext.Request.Path);
        var message = string.IsNullOrWhiteSpace(badReq.Message) ? "Invalid request payload or parameter." : badReq.Message;

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        httpContext.Response.ContentType = "application/json";
        await httpContext.Response.WriteAsJsonAsync(new ErrorResponseDto { Message = message }, cancellationToken);

        return true;
    }
}