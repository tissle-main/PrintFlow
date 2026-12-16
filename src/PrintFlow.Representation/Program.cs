using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PrintFlow.Representation;
using PrintFlow.Representation.Services;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//Behind nginx the API shares the page origin. With the Blazor dev server, ApiBaseUrl points to the API's own port.
string apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
builder.Services.AddScoped(_ =>
{
    HttpClient client = new()
    {
        BaseAddress = new Uri(apiBaseUrl),
    };
    return client;
});
builder.Services.AddScoped<SystemApiClient>();

await builder.Build().RunAsync();