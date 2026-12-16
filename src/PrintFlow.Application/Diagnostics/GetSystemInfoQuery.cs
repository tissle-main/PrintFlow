using Mediator;

namespace PrintFlow.Application.Diagnostics;

public sealed record GetSystemInfoQuery : IQuery<SystemInfoResponse>;