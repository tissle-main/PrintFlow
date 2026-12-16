using PrintFlow.Application.Abstractions;

namespace PrintFlow.UnitTests.Fakes;

internal sealed class StubDatabaseStatusProbe(DatabaseStatus thisStatus) : IDatabaseStatusProbe
{
    #region IDatabaseStatusProbe
    public Task<DatabaseStatus> CheckAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(thisStatus);
    }
    #endregion
}