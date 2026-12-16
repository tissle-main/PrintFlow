namespace PrintFlow.Representation.Services;

internal sealed record SystemInfo(
    string Application,
    string Version,
    string Environment,
    DateTimeOffset ServerTimeUtc,
    DatabaseInfo Database
);