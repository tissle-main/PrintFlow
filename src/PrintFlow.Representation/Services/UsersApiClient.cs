using System.Globalization;
using System.Net.Http.Json;

namespace PrintFlow.Representation.Services;

internal sealed class UsersApiClient(HttpClient thisHttp)
{
    public async Task<PagedResult<UserInfo>> ListAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        Uri uri = new(string.Create(CultureInfo.InvariantCulture, $"api/admin/users?page={page}&pageSize={pageSize}"), UriKind.Relative);
        using HttpResponseMessage response = await thisHttp.GetAsync(uri, cancellationToken);
        return await ApiResponses.ReadAsync<PagedResult<UserInfo>>(response, cancellationToken);
    }
    public async Task<UserInfo> ChangeRoleAsync(UserRoleChange change, CancellationToken cancellationToken = default)
    {
        Uri uri = new(string.Create(CultureInfo.InvariantCulture, $"api/admin/users/{change.UserId}/role"), UriKind.Relative);
        using HttpResponseMessage response = await thisHttp.PatchAsJsonAsync(
            requestUri: uri,
            value: new ChangeRoleRequest(change.Role),
            options: ApiJson.Options,
            cancellationToken: cancellationToken
        );
        return await ApiResponses.ReadAsync<UserInfo>(response, cancellationToken);
    }
}