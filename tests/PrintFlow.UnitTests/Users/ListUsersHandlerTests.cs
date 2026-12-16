using PrintFlow.Application.Common;
using PrintFlow.Application.Errors;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;
using PrintFlow.UnitTests.Fakes;

namespace PrintFlow.UnitTests.Users;

public sealed class ListUsersHandlerTests
{
    #region Static
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);
    #endregion

    #region Instance
    [Fact]
    public async Task Handle_ReturnsPage_WhenCurrentUserIsAdmin()
    {
        //Arrange
        FakeIdentityService identity = new(Now);
        UserResponse admin = identity.Add("admin@example.com", "Secret_123", UserRole.Admin);
        identity.Add("user@example.com", "Secret_123", UserRole.User);
        ListUsersHandler handler = new(new StubCurrentUser(admin.Id, UserRole.Admin), identity);

        //Act
        PagedResponse<UserResponse> result = await handler.Handle(new ListUsersQuery(Page: 1, PageSize: 1), TestContext.Current.CancellationToken);

        //Assert
        result.Items.Should().ContainSingle().Which.Should().Be(admin);
        result.TotalCount.Should().Be(2);
    }

    [Theory]
    [InlineData(UserRole.User)]
    [InlineData(UserRole.Operator)]
    public async Task Handle_Throws_WhenCurrentUserIsNotAdmin(UserRole role)
    {
        //Arrange
        ListUsersHandler handler = new(new StubCurrentUser(Guid.NewGuid(), role), new FakeIdentityService(Now));

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new ListUsersQuery(Page: 1, PageSize: 20), TestContext.Current.CancellationToken);
        };

        //Assert
        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task Handle_Throws_WhenRequestIsAnonymous()
    {
        //Arrange
        ListUsersHandler handler = new(StubCurrentUser.Anonymous, new FakeIdentityService(Now));

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new ListUsersQuery(Page: 1, PageSize: 20), TestContext.Current.CancellationToken);
        };

        //Assert
        await act.Should().ThrowAsync<AuthenticationFailedException>();
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, Paging.MaxPageSize + 1)]
    public async Task Handle_Throws_WhenPagingIsOutOfRange(int page, int pageSize)
    {
        //Arrange
        ListUsersHandler handler = new(new StubCurrentUser(Guid.NewGuid(), UserRole.Admin), new FakeIdentityService(Now));

        //Act
        Func<Task> act = async Task() =>
        {
            await handler.Handle(new ListUsersQuery(page, pageSize), TestContext.Current.CancellationToken);
        };

        //Assert
        await act.Should().ThrowAsync<RequestValidationException>();
    }
    #endregion
}