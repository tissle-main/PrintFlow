using PrintFlow.Application.Auth;
using PrintFlow.Application.Errors;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;
using PrintFlow.UnitTests.Fakes;

namespace PrintFlow.UnitTests.Auth;

public sealed class LoginUserHandlerTests
{
    #region Static
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ExpiresAt = Now.AddHours(1);
    #endregion

    #region Instance
    [Fact]
    public async Task Handle_ReturnsTokenAndUser_WhenCredentialsAreValid()
    {
        //Arrange
        FakeIdentityService identity = new(Now);
        UserResponse operatorUser = identity.Add("operator@example.com", "Secret_123", UserRole.Operator);
        LoginUserHandler handler = new(identity, new StubAccessTokenIssuer(ExpiresAt));

        //Act
        LoginUserResponse result = await handler.Handle(
            command: new LoginUserCommand("operator@example.com", "Secret_123"),
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        result.Should().BeEquivalentTo(new LoginUserResponse($"token-for-{operatorUser.Id}", ExpiresAt, operatorUser));
    }

    [Fact]
    public async Task Handle_Throws_WhenPasswordIsWrong()
    {
        //Arrange
        FakeIdentityService identity = new(Now);
        identity.Add("user@example.com", "Secret_123", UserRole.User);
        LoginUserHandler handler = new(identity, new StubAccessTokenIssuer(ExpiresAt));

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new LoginUserCommand("user@example.com", "wrong"), TestContext.Current.CancellationToken);
        };

        //Assert
        await act.Should().ThrowAsync<AuthenticationFailedException>();
    }
    #endregion
}