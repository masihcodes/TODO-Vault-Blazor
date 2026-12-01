using System.Text.Json;
using System.Text.Json.Serialization;
using TODOs.API.src.EndPoints;
using TODOs.API.src.Extensions;
using TODOs.API.src.Middleware;
using TODOs.API.src.Services;



var builder = WebApplication.CreateBuilder(args);


builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
builder.Services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);


builder.Services.AddDb(builder.Configuration);
builder.Services.AddJwt(builder.Configuration);
builder.Services.ConfigureSwagger();

builder.Services.AddValidation();
// builder.Services.AddProblemDetails();
builder.Services.AddProblemDetails(o =>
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
builder.Services.AddExceptionHandler<ExceptionHandler>();
// builder.Services.AddExceptionHandler<GeneralExceptionHandler>();

builder.Services.AddScoped<IToDoService, ToDoService>();



var app = builder.Build();

app.UseHttpsRedirection();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseMiddleware<ApiKey>();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapToDoEndpoints();

app.Run();