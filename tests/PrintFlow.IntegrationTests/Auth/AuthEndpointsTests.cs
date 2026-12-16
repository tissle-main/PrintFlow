using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using PrintFlow.Application.Auth;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;
using PrintFlow.IntegrationTests.Infrastructure;

namespace PrintFlow.IntegrationTests.Auth;

[Collection(ApiTestGroup.Name)]
public sealed class AuthEndpointsTests(PrintFlowApiFactory factory)
{
    #region Instance
    private readonly PrintFlowApiFactory factory = factory;
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task Register_CreatesAccountWithUserRole()
    {
        //Arrange
        string email = AuthTestClient.NewEmail();

        //Act
        using HttpResponseMessage response = await this.client.RegisterAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken);
        UserResponse? user = await response.Content.ReadFromJsonAsync<UserResponse>(TestJson.Options, TestContext.Current.CancellationToken);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        user.Should().NotBeNull();
        user!.Email.Should().Be(email);
        user.Role.Should().Be(UserRole.User);
    }

    [Fact]
    public async Task Register_ReturnsConflict_WhenEmailIsTaken()
    {
        //Arrange
        string email = AuthTestClient.NewEmail();
        using HttpResponseMessage first = await this.client.RegisterAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken);

        //Act
        using HttpResponseMessage second = await this.client.RegisterAsync(
            email: email.ToUpperInvariant(),
            password: AuthTestClient.Password,
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        first.StatusCode.Should().Be(HttpStatusCode.Created);
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_CreatesOneAccount_WhenSameEmailIsRegisteredConcurrently()
    {
        //Arrange
        string email = AuthTestClient.NewEmail();

        //Act
        HttpResponseMessage[] responses = await Task.WhenAll(
            this.client.RegisterAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken),
            this.client.RegisterAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken)
        );
        HttpStatusCode[] statuses = responses.Select(static r => r.StatusCode).ToArray();

        //Assert
        statuses.Should().BeEquivalentTo([HttpStatusCode.Created, HttpStatusCode.Conflict]);
    }

    [Fact]
    public async Task Register_ReturnsValidationProblem_WhenPasswordIsWeak()
    {
        //Act
        using HttpResponseMessage response = await this.client.RegisterAsync(
            email: AuthTestClient.NewEmail(),
            password: "weak",
            cancellationToken: TestContext.Current.CancellationToken
        );
        HttpValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("password");
    }

    [Fact]
    public async Task Login_ReturnsJwtWithUserIdAndRole()
    {
        //Arrange
        string email = AuthTestClient.NewEmail();
        using HttpResponseMessage registered = await this.client.RegisterAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken);

        //Act
        LoginUserResponse login = await this.client.SignInAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken);
        JsonWebToken token = new(login.AccessToken);

        //Assert
        token.Subject.Should().Be(login.User.Id.ToString());
        token.GetClaim("role").Value.Should().Be(nameof(UserRole.User));
        token.GetClaim("email").Value.Should().Be(email);
        login.ExpiresAt.Should().BeAfter(DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenPasswordIsWrong()
    {
        //Arrange
        string email = AuthTestClient.NewEmail();
        using HttpResponseMessage registered = await this.client.RegisterAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken);

        //Act
        using HttpResponseMessage response = await this.client.LoginAsync(email, "Wrong_password_1", TestContext.Current.CancellationToken);
        ProblemDetails? problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        problem.Should().NotBeNull();
    }

    [Fact]
    public async Task Me_ReturnsUnauthorized_WithoutToken()
    {
        //Act
        using HttpResponseMessage response = await this.client.GetAsync(
            requestUri: new Uri("/api/auth/me", UriKind.Relative),
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_ReturnsUnauthorized_WhenTokenSignatureIsInvalid()
    {
        //Arrange
        LoginUserResponse login = await this.client.RegisterAndSignInAsync(TestContext.Current.CancellationToken);
        string replacement = login.AccessToken.EndsWith("AAAA", StringComparison.Ordinal) ? "BBBB" : "AAAA";
        string tampered = login.AccessToken[..^4] + replacement;
        using HttpClient tamperedClient = this.factory.CreateClient(tampered);

        //Act
        using HttpResponseMessage response = await tamperedClient.GetAsync(
            requestUri: new Uri("/api/auth/me", UriKind.Relative),
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_ReturnsSignedInUser()
    {
        //Arrange
        LoginUserResponse login = await this.client.RegisterAndSignInAsync(TestContext.Current.CancellationToken);
        using HttpClient userClient = this.factory.CreateClient(login.AccessToken);

        //Act
        UserResponse? user = await userClient.GetFromJsonAsync<UserResponse>(
            requestUri: new Uri("/api/auth/me", UriKind.Relative),
            options: TestJson.Options,
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        user.Should().Be(login.User);
    }
    #endregion
}