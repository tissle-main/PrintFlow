using System.Net;
using System.Net.Http.Json;
using PrintFlow.Application.Auth;
using PrintFlow.Application.Common;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;
using PrintFlow.IntegrationTests.Infrastructure;

namespace PrintFlow.IntegrationTests.Users;

[Collection(ApiTestGroup.Name)]
public sealed class AdminUserEndpointsTests(PrintFlowApiFactory factory)
{
    #region Static
    private static readonly Uri UsersUri = new("/api/admin/users?page=1&pageSize=100", UriKind.Relative);

    private static Uri RoleUri(Guid userId)
    {
        return new Uri($"/api/admin/users/{userId}/role", UriKind.Relative);
    }
    #endregion

    #region Instance
    private readonly PrintFlowApiFactory factory = factory;
    private readonly HttpClient client = factory.CreateClient();

    private async Task<HttpClient> CreateAdminClientAsync()
    {
        LoginUserResponse admin = await this.client.SignInAsync(
            email: PrintFlowApiFactory.AdminEmail,
            password: PrintFlowApiFactory.AdminPassword,
            cancellationToken: TestContext.Current.CancellationToken
        );
        return this.factory.CreateClient(admin.AccessToken);
    }

    [Fact]
    public async Task SeededAdministratorHasAdminRole()
    {
        //Act
        LoginUserResponse admin = await this.client.SignInAsync(
            email: PrintFlowApiFactory.AdminEmail,
            password: PrintFlowApiFactory.AdminPassword,
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        admin.User.Role.Should().Be(UserRole.Admin);
    }

    [Fact]
    public async Task ListUsers_ReturnsUnauthorized_WithoutToken()
    {
        //Act
        using HttpResponseMessage response = await this.client.GetAsync(UsersUri, TestContext.Current.CancellationToken);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ListUsers_ReturnsForbidden_ForUser()
    {
        //Arrange
        LoginUserResponse user = await this.client.RegisterAndSignInAsync(TestContext.Current.CancellationToken);
        using HttpClient userClient = this.factory.CreateClient(user.AccessToken);

        //Act
        using HttpResponseMessage response = await userClient.GetAsync(UsersUri, TestContext.Current.CancellationToken);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ListUsers_ReturnsUsersWithRoles_ForAdmin()
    {
        //Arrange
        LoginUserResponse user = await this.client.RegisterAndSignInAsync(TestContext.Current.CancellationToken);
        using HttpClient adminClient = await this.CreateAdminClientAsync();

        //Act
        PagedResponse<UserResponse>? page = await adminClient.GetFromJsonAsync<PagedResponse<UserResponse>>(
            requestUri: UsersUri,
            options: TestJson.Options,
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        page.Should().NotBeNull();
        page!.Items.Should().Contain(user.User);
        page.Items.Should().Contain(static u => u.Email == PrintFlowApiFactory.AdminEmail && u.Role == UserRole.Admin);
    }

    [Fact]
    public async Task ListUsers_ReturnsBadRequest_WhenPageSizeIsTooLarge()
    {
        //Arrange
        using HttpClient adminClient = await this.CreateAdminClientAsync();

        //Act
        using HttpResponseMessage response = await adminClient.GetAsync(
            requestUri: new Uri("/api/admin/users?pageSize=1000", UriKind.Relative),
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ChangeRole_GrantsOperatorRole_FromNextSignIn()
    {
        //Arrange
        string email = AuthTestClient.NewEmail();
        using HttpResponseMessage registered = await this.client.RegisterAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken);
        LoginUserResponse before = await this.client.SignInAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken);
        using HttpClient adminClient = await this.CreateAdminClientAsync();

        //Act
        using HttpResponseMessage response = await adminClient.PatchAsJsonAsync(
            requestUri: RoleUri(before.User.Id),
            value: new { Role = "Operator" },
            cancellationToken: TestContext.Current.CancellationToken
        );
        UserResponse? changed = await response.Content.ReadFromJsonAsync<UserResponse>(TestJson.Options, TestContext.Current.CancellationToken);
        LoginUserResponse after = await this.client.SignInAsync(email, AuthTestClient.Password, TestContext.Current.CancellationToken);
        using HttpClient operatorClient = this.factory.CreateClient(after.AccessToken);
        using HttpResponseMessage operatorListsUsers = await operatorClient.GetAsync(UsersUri, TestContext.Current.CancellationToken);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        changed!.Role.Should().Be(UserRole.Operator);
        after.User.Role.Should().Be(UserRole.Operator);
        operatorListsUsers.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ChangeRole_ReturnsForbidden_ForUser()
    {
        //Arrange
        LoginUserResponse user = await this.client.RegisterAndSignInAsync(TestContext.Current.CancellationToken);
        using HttpClient userClient = this.factory.CreateClient(user.AccessToken);

        //Act
        using HttpResponseMessage response = await userClient.PatchAsJsonAsync(
            requestUri: RoleUri(user.User.Id),
            value: new { Role = "Admin" },
            cancellationToken: TestContext.Current.CancellationToken
        );
        LoginUserResponse after = await this.client.SignInAsync(user.User.Email, AuthTestClient.Password, TestContext.Current.CancellationToken);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        after.User.Role.Should().Be(UserRole.User);
    }

    [Fact]
    public async Task ChangeRole_ReturnsConflict_WhenAdminChangesOwnRole()
    {
        //Arrange
        LoginUserResponse admin = await this.client.SignInAsync(
            email: PrintFlowApiFactory.AdminEmail,
            password: PrintFlowApiFactory.AdminPassword,
            cancellationToken: TestContext.Current.CancellationToken
        );
        using HttpClient adminClient = this.factory.CreateClient(admin.AccessToken);

        //Act
        using HttpResponseMessage response = await adminClient.PatchAsJsonAsync(
            requestUri: RoleUri(admin.User.Id),
            value: new { Role = "User" },
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ChangeRole_ReturnsNotFound_WhenUserDoesNotExist()
    {
        //Arrange
        using HttpClient adminClient = await this.CreateAdminClientAsync();

        //Act
        using HttpResponseMessage response = await adminClient.PatchAsJsonAsync(
            requestUri: RoleUri(Guid.NewGuid()),
            value: new { Role = "Operator" },
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ChangeRole_ReturnsBadRequest_WhenRoleIsUnknown()
    {
        //Arrange
        LoginUserResponse user = await this.client.RegisterAndSignInAsync(TestContext.Current.CancellationToken);
        using HttpClient adminClient = await this.CreateAdminClientAsync();

        //Act
        using HttpResponseMessage response = await adminClient.PatchAsJsonAsync(
            requestUri: RoleUri(user.User.Id),
            value: new { Role = "Superuser" },
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    #endregion
}