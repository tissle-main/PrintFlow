using PrintFlow.Application.Errors;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;
using PrintFlow.UnitTests.Fakes;

namespace PrintFlow.UnitTests.Users;

public sealed class ChangeUserRoleHandlerTests
{
    #region Static
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);
    #endregion

    #region Instance
    [Fact]
    public async Task Handle_ChangesRole_WhenCurrentUserIsAdmin()
    {
        //Arrange
        FakeIdentityService identity = new(Now);
        UserResponse admin = identity.Add("admin@example.com", "Secret_123", UserRole.Admin);
        UserResponse user = identity.Add("user@example.com", "Secret_123", UserRole.User);
        ChangeUserRoleHandler handler = new(new StubCurrentUser(admin.Id, UserRole.Admin), identity);

        //Act
        UserResponse result = await handler.Handle(new ChangeUserRoleCommand(user.Id, UserRole.Operator), TestContext.Current.CancellationToken);

        //Assert
        result.Role.Should().Be(UserRole.Operator);
    }

    [Fact]
    public async Task Handle_Throws_WhenCurrentUserIsNotAdmin()
    {
        //Arrange
        FakeIdentityService identity = new(Now);
        UserResponse operatorUser = identity.Add("operator@example.com", "Secret_123", UserRole.Operator);
        UserResponse user = identity.Add("user@example.com", "Secret_123", UserRole.User);
        ChangeUserRoleHandler handler = new(new StubCurrentUser(operatorUser.Id, UserRole.Operator), identity);

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new ChangeUserRoleCommand(user.Id, UserRole.Admin), TestContext.Current.CancellationToken);
        };

        //Assert
        await act.Should().ThrowAsync<ForbiddenException>();
        identity.Users.Should().Contain(user);
    }

    [Fact]
    public async Task Handle_Throws_WhenAdminChangesOwnRole()
    {
        //Arrange
        FakeIdentityService identity = new(Now);
        UserResponse admin = identity.Add("admin@example.com", "Secret_123", UserRole.Admin);
        ChangeUserRoleHandler handler = new(new StubCurrentUser(admin.Id, UserRole.Admin), identity);

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new ChangeUserRoleCommand(admin.Id, UserRole.User), TestContext.Current.CancellationToken);
        };

        //Assert
        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Handle_Throws_WhenUserDoesNotExist()
    {
        //Arrange
        ChangeUserRoleHandler handler = new(new StubCurrentUser(Guid.NewGuid(), UserRole.Admin), new FakeIdentityService(Now));

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new ChangeUserRoleCommand(Guid.NewGuid(), UserRole.Operator), TestContext.Current.CancellationToken);
        };

        //Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_Throws_WhenRoleIsUnknown()
    {
        //Arrange
        ChangeUserRoleHandler handler = new(new StubCurrentUser(Guid.NewGuid(), UserRole.Admin), new FakeIdentityService(Now));

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new ChangeUserRoleCommand(Guid.NewGuid(), (UserRole)42), TestContext.Current.CancellationToken);
        };

        //Assert
        await act.Should().ThrowAsync<RequestValidationException>();
    }
    #endregion
}