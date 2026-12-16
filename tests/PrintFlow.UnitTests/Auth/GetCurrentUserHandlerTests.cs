using PrintFlow.Application.Auth;
using PrintFlow.Application.Errors;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;
using PrintFlow.UnitTests.Fakes;

namespace PrintFlow.UnitTests.Auth;

public sealed class GetCurrentUserHandlerTests
{
    #region Static
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);
    #endregion

    #region Instance
    [Fact]
    public async Task Handle_ReturnsSignedInUser()
    {
        //Arrange
        FakeIdentityService identity = new(Now);
        UserResponse user = identity.Add("user@example.com", "Secret_123", UserRole.User);
        GetCurrentUserHandler handler = new(new StubCurrentUser(user.Id, UserRole.User), identity);

        //Act
        UserResponse result = await handler.Handle(new GetCurrentUserQuery(), TestContext.Current.CancellationToken);

        //Assert
        result.Should().Be(user);
    }

    [Fact]
    public async Task Handle_Throws_WhenRequestIsAnonymous()
    {
        //Arrange
        GetCurrentUserHandler handler = new(StubCurrentUser.Anonymous, new FakeIdentityService(Now));

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new GetCurrentUserQuery(), TestContext.Current.CancellationToken);
        };

        //Assert
        await act.Should().ThrowAsync<AuthenticationFailedException>();
    }
    #endregion
}