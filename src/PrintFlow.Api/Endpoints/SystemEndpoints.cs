using Mediator;
using Microsoft.AspNetCore.Http.HttpResults;
using PrintFlow.Application.Diagnostics;

namespace PrintFlow.Api.Endpoints;

internal static class SystemEndpoints
{
    public static IEndpointRouteBuilder MapSystemEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/system").WithTags("System");
        RouteHandlerBuilder getInfo = group.MapGet(
            pattern: "/info",
            handler: static async Task<Ok<SystemInfoResponse>>(IMediator mediator, CancellationToken cancellationToken) =>
            {
                SystemInfoResponse info = await mediator.Send(new GetSystemInfoQuery(), cancellationToken);
                return TypedResults.Ok(info);
            }
        );
        getInfo.WithName("GetSystemInfo");
        getInfo.WithSummary("Application and database status");
        return app;
    }
}