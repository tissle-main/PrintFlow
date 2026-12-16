using Mediator;
using PrintFlow.Application.Abstractions;

namespace PrintFlow.Application.Diagnostics;

public sealed class GetSystemInfoHandler(
    ApplicationInfo thisApplicationInfo,
    IDatabaseStatusProbe thisDatabaseStatusProbe,
    TimeProvider thisTimeProvider
) : IQueryHandler<GetSystemInfoQuery, SystemInfoResponse>
{
    #region IQueryHandler<GetSystemInfoQuery, SystemInfoResponse>
    public async ValueTask<SystemInfoResponse> Handle(GetSystemInfoQuery query, CancellationToken cancellationToken)
    {
        DatabaseStatus database = await thisDatabaseStatusProbe.CheckAsync(cancellationToken);
        return new SystemInfoResponse(
            Application: thisApplicationInfo.Name,
            Version: thisApplicationInfo.Version,
            Environment: thisApplicationInfo.Environment,
            ServerTimeUtc: thisTimeProvider.GetUtcNow(),
            Database: database
        );
    }
    #endregion
}