using TODOs.Models.DOTs;

namespace TODOs.API.src.Middleware;

public class ApiKey(RequestDelegate next, IConfiguration configuration)
{
    public async Task InvokeAsync(HttpContext context)
    {

        if (!(context.Request.Path.Value ?? "").StartsWith("/api") && !(context.Request.Path.Value ?? "").Contains("swagger"))
        {
            context.Response.StatusCode = 401; // Unauthorized
            await context.Response.WriteAsJsonAsync(new ErrorResponseDto { Message = "Unauthorized, You are not authorized to access this resource" });
            return;
        }

        var apiKey = configuration["ApiKey"];

        if (!context.Request.Headers.TryGetValue("ApiKey", out var extractedApiKey) || apiKey != extractedApiKey)
        {
            context.Response.StatusCode = 401; // Unauthorized
            await context.Response.WriteAsJsonAsync(new ErrorResponseDto { Message = "Unauthorized, Invalid API Key" });
            return;
        }

        await next(context);
    }
}

