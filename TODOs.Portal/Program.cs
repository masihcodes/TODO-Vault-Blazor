using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TODOs.Portal;
using Blazor.Sonner.Extensions;
using TODOs.Portal.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var BaseAddress = config["ApiUrl"] ?? "http://localhost:5000/";
    return new HttpClient { BaseAddress = new Uri(BaseAddress) };
});

builder.Services.AddSonner();
builder.Services.AddScoped<Session>();



await builder.Build().RunAsync();
