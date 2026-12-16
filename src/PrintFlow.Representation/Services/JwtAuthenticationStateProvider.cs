using System.Buffers.Text;
using System.Security.Claims;
using System.Text.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;

namespace PrintFlow.Representation.Services;

internal sealed class JwtAuthenticationStateProvider(
    ILocalStorageService thisLocalStorage,
    TimeProvider thisTimeProvider
) : AuthenticationStateProvider
{
    #region Static
    public const string RoleClaim = "role";
    public const string UserIdClaim = "sub";
    private const string EmailClaim = "email";
    private const string TokenKey = "printflow.accessToken";

    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

    //The API checks the signature; here the payload only drives the UI.
    private static ClaimsPrincipal? ReadPrincipal(string token, DateTimeOffset now)
    {
        string[] parts = token.Split('.');
        if(parts.Length != 3)
        {
            return null;
        }
        try
        {
            using JsonDocument document = JsonDocument.Parse(Base64Url.DecodeFromChars(parts[1]));
            JsonElement payload = document.RootElement;
            if(!IsActive(payload, now))
            {
                return null;
            }
            List<Claim> claims = [];
            foreach(JsonProperty property in payload.EnumerateObject())
            {
                if(property.Value.ValueKind == JsonValueKind.String)
                {
                    claims.Add(new Claim(property.Name, property.Value.GetString() ?? ""));
                }
            }
            ClaimsIdentity identity = new(claims, authenticationType: "jwt", nameType: EmailClaim, roleType: RoleClaim);
            return new ClaimsPrincipal(identity);
        }
        catch(FormatException)
        {
            return null;
        }
        catch(JsonException)
        {
            return null;
        }

        static bool IsActive(JsonElement payload, DateTimeOffset now)
        {
            return payload.TryGetProperty("exp", out JsonElement exp) && exp.TryGetInt64(out long seconds) && DateTimeOffset.FromUnixTimeSeconds(seconds) > now;
        }
    }
    #endregion

    #region Instance
    public async Task<string?> GetTokenAsync(CancellationToken cancellationToken)
    {
        string? token = await thisLocalStorage.GetItemAsStringAsync(TokenKey, cancellationToken);
        if(string.IsNullOrEmpty(token))
        {
            return null;
        }
        ClaimsPrincipal? principal = ReadPrincipal(token, thisTimeProvider.GetUtcNow());
        return principal is null ? null : token;
    }
    public async Task SignInAsync(string token)
    {
        await thisLocalStorage.SetItemAsStringAsync(TokenKey, token);
        base.NotifyAuthenticationStateChanged(this.GetAuthenticationStateAsync());
    }
    public async Task SignOutAsync()
    {
        await thisLocalStorage.RemoveItemAsync(TokenKey);
        base.NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }
    #endregion

    #region Base
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        string? token = await thisLocalStorage.GetItemAsStringAsync(TokenKey);
        if(string.IsNullOrEmpty(token))
        {
            return Anonymous;
        }
        ClaimsPrincipal? principal = ReadPrincipal(token, thisTimeProvider.GetUtcNow());
        if(principal is null)
        {
            await thisLocalStorage.RemoveItemAsync(TokenKey);
            return Anonymous;
        }
        return new AuthenticationState(principal);
    }
    #endregion
}