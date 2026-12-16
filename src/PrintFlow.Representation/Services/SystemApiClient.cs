using System.Net.Http.Json;

namespace PrintFlow.Representation.Services;

internal sealed class SystemApiClient(HttpClient thisHttp)
{
    public Task<SystemInfo?> GetInfoAsync(CancellationToken cancellationToken = default)
    {
        return thisHttp.GetFromJsonAsync<SystemInfo>(new Uri("api/system/info", UriKind.Relative), cancellationToken);
    }
    public async Task<string> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await thisHttp.GetAsync(new Uri("health", UriKind.Relative), cancellationToken);
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}