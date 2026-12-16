using PrintFlow.Application.Abstractions;

namespace PrintFlow.Application.Diagnostics;

public sealed record SystemInfoResponse(
    string Application,
    string Version,
    string Environment,
    DateTimeOffset ServerTimeUtc,
    DatabaseStatus Database
);