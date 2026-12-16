using System.Net.Http.Json;

namespace PrintFlow.Representation.Services;

internal sealed class AuthApiClient(HttpClient thisHttp)
{
    public async Task<LoginResult> LoginAsync(Credentials credentials, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await thisHttp.PostAsJsonAsync(
            requestUri: new Uri("api/auth/login", UriKind.Relative),
            value: credentials,
            options: ApiJson.Options,
            cancellationToken: cancellationToken
        );
        return await ApiResponses.ReadAsync<LoginResult>(response, cancellationToken);
    }
    public async Task<UserInfo> RegisterAsync(Credentials credentials, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await thisHttp.PostAsJsonAsync(
            requestUri: new Uri("api/auth/register", UriKind.Relative),
            value: credentials,
            options: ApiJson.Options,
            cancellationToken: cancellationToken
        );
        return await ApiResponses.ReadAsync<UserInfo>(response, cancellationToken);
    }
}