using System.Net.Http.Headers;
using System.Net.Http.Json;
using PrintFlow.Application.Auth;

namespace PrintFlow.IntegrationTests.Infrastructure;

internal static class AuthTestClient
{
    public const string Password = "Secret_123";

    public static string NewEmail()
    {
        return $"user-{Guid.NewGuid():N}@printflow.test";
    }
    public static Task<HttpResponseMessage> RegisterAsync(this HttpClient client, string email, string password, CancellationToken cancellationToken)
    {
        return client.PostAsJsonAsync(
            requestUri: new Uri("/api/auth/register", UriKind.Relative),
            value: new RegisterUserCommand(email, password),
            options: TestJson.Options,
            cancellationToken: cancellationToken
        );
    }
    public static Task<HttpResponseMessage> LoginAsync(this HttpClient client, string email, string password, CancellationToken cancellationToken)
    {
        return client.PostAsJsonAsync(
            requestUri: new Uri("/api/auth/login", UriKind.Relative),
            value: new LoginUserCommand(email, password),
            options: TestJson.Options,
            cancellationToken: cancellationToken
        );
    }
    public static async Task<LoginUserResponse> SignInAsync(this HttpClient client, string email, string password, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await client.LoginAsync(email, password, cancellationToken);
        response.EnsureSuccessStatusCode();
        LoginUserResponse? login = await response.Content.ReadFromJsonAsync<LoginUserResponse>(TestJson.Options, cancellationToken);
        return login ?? throw new InvalidOperationException("Login returned an empty body.");
    }
    public static async Task<LoginUserResponse> RegisterAndSignInAsync(this HttpClient client, CancellationToken cancellationToken)
    {
        string email = NewEmail();
        using HttpResponseMessage registered = await client.RegisterAsync(email, Password, cancellationToken);
        registered.EnsureSuccessStatusCode();
        return await client.SignInAsync(email, Password, cancellationToken);
    }
    public static HttpClient CreateClient(this PrintFlowApiFactory factory, string accessToken)
    {
        HttpClient client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }
}