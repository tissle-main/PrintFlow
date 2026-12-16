namespace PrintFlow.Application.Abstractions;

public sealed record DatabaseStatus(
    bool CanConnect,
    string? ServerVersion,
    int AppliedMigrations,
    int PendingMigrations
)
{
    #region Static
    public static DatabaseStatus Unavailable { get; } = new(CanConnect: false, ServerVersion: null, AppliedMigrations: 0, PendingMigrations: 0);
    #endregion
}