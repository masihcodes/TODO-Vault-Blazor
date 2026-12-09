using System;

namespace TODOs.API.src.Extensions;

public static class CustomizeProblemDetails
{
    public static void AddCustomizeProblemDetails(this IServiceCollection services)
    {
        services.AddProblemDetails(o =>
        {
            o.CustomizeProblemDetails = context =>
            {
                if (context.ProblemDetails is HttpValidationProblemDetails validation)
                {
                    validation.Extensions["message"] = string.Join(" ● ", validation.Errors.Values.SelectMany(messages => messages));
                    validation.Extensions["timestamp"] = DateTime.UtcNow;
                }
            };
        });
    }
}
