namespace PrintFlow.Representation.Services;

internal sealed record DatabaseInfo(bool CanConnect, string? ServerVersion, int AppliedMigrations, int PendingMigrations);