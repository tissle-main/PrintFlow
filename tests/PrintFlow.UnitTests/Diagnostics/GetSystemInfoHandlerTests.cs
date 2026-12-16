using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Diagnostics;
using PrintFlow.UnitTests.Fakes;

namespace PrintFlow.UnitTests.Diagnostics;

public sealed class GetSystemInfoHandlerTests
{
    #region Static
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);
    private static readonly ApplicationInfo AppInfo = new(Name: "PrintFlow", Version: "0.1.0", Environment: "Testing");
    #endregion

    #region Instance
    [Fact]
    public async Task Handle_ReturnsApplicationInfoAndDatabaseStatus()
    {
        //Arrange
        DatabaseStatus database = new(CanConnect: true, ServerVersion: "18.1", AppliedMigrations: 2, PendingMigrations: 0);
        GetSystemInfoHandler handler = new(AppInfo, new StubDatabaseStatusProbe(database), new FixedTimeProvider(Now));

        //Act
        SystemInfoResponse result = await handler.Handle(new GetSystemInfoQuery(), TestContext.Current.CancellationToken);

        //Assert
        result.Should().BeEquivalentTo(new SystemInfoResponse(
            Application: "PrintFlow",
            Version: "0.1.0",
            Environment: "Testing",
            ServerTimeUtc: Now,
            Database: database
        ));
    }

    [Fact]
    public async Task Handle_ReportsUnavailableDatabase()
    {
        //Arrange
        GetSystemInfoHandler handler = new(AppInfo, new StubDatabaseStatusProbe(DatabaseStatus.Unavailable), new FixedTimeProvider(Now));

        //Act
        SystemInfoResponse result = await handler.Handle(new GetSystemInfoQuery(), TestContext.Current.CancellationToken);

        //Assert
        result.Database.CanConnect.Should().BeFalse();
        result.Database.ServerVersion.Should().BeNull();
    }
    #endregion
}