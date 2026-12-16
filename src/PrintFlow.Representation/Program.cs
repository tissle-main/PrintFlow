using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PrintFlow.Representation;
using PrintFlow.Representation.Services;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(static services => services.GetRequiredService<JwtAuthenticationStateProvider>());

//Behind nginx the API shares the page origin. With the Blazor dev server, ApiBaseUrl points to the API's own port.
string apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
builder.Services.AddScoped(services =>
{
    AuthorizationMessageHandler handler = new(services.GetRequiredService<JwtAuthenticationStateProvider>())
    {
        InnerHandler = new HttpClientHandler(),
    };
    HttpClient client = new(handler)
    {
        BaseAddress = new Uri(apiBaseUrl),
    };
    return client;
});
builder.Services.AddScoped<SystemApiClient>();
builder.Services.AddScoped<AuthApiClient>();
builder.Services.AddScoped<UsersApiClient>();

await builder.Build().RunAsync();