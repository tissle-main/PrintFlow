using PrintFlow.Application.Auth;
using PrintFlow.Application.Errors;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;
using PrintFlow.UnitTests.Fakes;

namespace PrintFlow.UnitTests.Auth;

public sealed class RegisterUserHandlerTests
{
    #region Static
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);
    #endregion

    #region Instance
    [Fact]
    public async Task Handle_CreatesUserWithUserRole()
    {
        //Arrange
        FakeIdentityService identity = new(Now);
        RegisterUserHandler handler = new(identity);

        //Act
        UserResponse user = await handler.Handle(new RegisterUserCommand(" alice@example.com ", "Secret_123"), TestContext.Current.CancellationToken);

        //Assert
        user.Role.Should().Be(UserRole.User);
        user.Email.Should().Be("alice@example.com");
        identity.Users.Should().ContainSingle();
    }

    [Fact]
    public async Task Handle_Throws_WhenEmailAndPasswordAreMissing()
    {
        //Arrange
        RegisterUserHandler handler = new(new FakeIdentityService(Now));

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new RegisterUserCommand(" ", ""), TestContext.Current.CancellationToken);
        };

        //Assert
        RequestValidationException exception = (await act.Should().ThrowAsync<RequestValidationException>()).Which;
        exception.Errors.Keys.Should().BeEquivalentTo(["email", "password"]);
    }
    #endregion
}