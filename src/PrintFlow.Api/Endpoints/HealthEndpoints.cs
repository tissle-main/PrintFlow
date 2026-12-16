using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace PrintFlow.Api.Endpoints;

internal static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        //Liveness: the process responds. No dependencies are checked.
        HealthCheckOptions liveOptions = new()
        {
            Predicate = static bool(HealthCheckRegistration _) =>
            {
                return false;
            },
        };
        app.MapHealthChecks("/health/live", liveOptions);
        app.MapHealthChecks("/health");
        return app;
    }
}