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
builder.Services.AddCustomizeProblemDetails();

builder.Services.AddExceptionHandler<ExceptionHandler>();
// builder.Services.AddExceptionHandler<GeneralExceptionHandler>();

builder.Services.AddScoped<IToDoService, ToDoService>();

builder.Services.AddCustomCors(builder.Configuration); // add cors



var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseCors("BlazorClient"); // add cors

app.UseMiddleware<ApiKey>();

app.UseAuthentication();
app.UseAuthorization();

app.AuthRoutes();
app.TODOsRoutes();

app.Run();