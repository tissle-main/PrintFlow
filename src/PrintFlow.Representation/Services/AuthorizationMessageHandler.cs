using System.Net;
using System.Net.Http.Headers;

namespace PrintFlow.Representation.Services;

internal sealed class AuthorizationMessageHandler(JwtAuthenticationStateProvider thisAuthentication) : DelegatingHandler
{
    #region Base
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string? token = await thisAuthentication.GetTokenAsync(cancellationToken);
        if(token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

        //The API rejected the token (expired or invalid): drop it so the UI asks to sign in again.
        if(IsRejected(token, response))
        {
            await thisAuthentication.SignOutAsync();
        }
        return response;

        static bool IsRejected(string? token, HttpResponseMessage response)
        {
            return token is not null && response.StatusCode == HttpStatusCode.Unauthorized;
        }
    }
    #endregion
}