
namespace TODOs.API.src.Extensions;

public static class CorsExtensions
{
    public static IServiceCollection AddCustomCors(this IServiceCollection services, IConfiguration config)
    {
        var portalOrigin = config["Cors:PortalOrigin"]?.Trim().TrimEnd('/');

        services.AddCors(options =>
        {
            options.AddPolicy("BlazorClient", policy =>
            {
                policy
                    .WithOrigins("https://localhost:4001", "http://localhost:4000")
                    .WithMethods("GET", "POST", "PUT", "DELETE")
                    .AllowAnyHeader()
                    .WithExposedHeaders("Retry-After", "ETag", "X-Request-ID");

                if (!string.IsNullOrEmpty(portalOrigin))
                    policy.WithOrigins(portalOrigin);
            });

            // options.AddPolicy("AllowAll", policy =>
            //     {
            //         policy
            //             .AllowAnyOrigin()
            //             .AllowAnyMethod()
            //             .AllowAnyHeader();
            //     });
        });
        return services;
    }
}
