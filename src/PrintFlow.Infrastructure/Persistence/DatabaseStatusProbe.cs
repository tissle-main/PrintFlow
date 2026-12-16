using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PrintFlow.Application.Abstractions;

namespace PrintFlow.Infrastructure.Persistence;

internal sealed partial class DatabaseStatusProbe(
    PrintFlowDbContext thisDbContext,
    ILogger<DatabaseStatusProbe> thisLogger
) : IDatabaseStatusProbe
{
    #region Static
    private const string ServerVersionSql = "SELECT current_setting('server_version') AS \"Value\"";

    [LoggerMessage(Level = LogLevel.Warning, Message = "Database status check failed")]
    private static partial void LogDatabaseUnavailable(ILogger logger, Exception exception);
    #endregion

    #region IDatabaseStatusProbe
    public async Task<DatabaseStatus> CheckAsync(CancellationToken cancellationToken)
    {
        try
        {
            IEnumerable<string> applied = await thisDbContext.Database.GetAppliedMigrationsAsync(cancellationToken);
            IEnumerable<string> pending = await thisDbContext.Database.GetPendingMigrationsAsync(cancellationToken);
            IQueryable<string> versionQuery = thisDbContext.Database.SqlQueryRaw<string>(ServerVersionSql);
            string version = await versionQuery.SingleAsync(cancellationToken);
            return new DatabaseStatus(CanConnect: true, version, applied.Count(), pending.Count());
        }
        catch(DbException ex)
        {
            LogDatabaseUnavailable(thisLogger, ex);
            return DatabaseStatus.Unavailable;
        }
    }
    #endregion
}