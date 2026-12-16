using Mediator;
using Microsoft.AspNetCore.Http.HttpResults;
using PrintFlow.Application.Auth;
using PrintFlow.Application.Users;

namespace PrintFlow.Api.Endpoints;

internal static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/auth").WithTags("Auth");
        RouteHandlerBuilder register = group.MapPost(
            pattern: "/register",
            handler: static async Task<Created<UserResponse>>(RegisterUserCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                UserResponse user = await mediator.Send(command, cancellationToken);
                return TypedResults.Created(new Uri("/api/auth/me", UriKind.Relative), user);
            }
        );
        register.WithName("RegisterUser");
        register.WithSummary("Register a new account with the User role");
        register.ProducesValidationProblem();
        register.ProducesProblem(StatusCodes.Status409Conflict);

        RouteHandlerBuilder login = group.MapPost(
            pattern: "/login",
            handler: static async Task<Ok<LoginUserResponse>>(LoginUserCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                LoginUserResponse response = await mediator.Send(command, cancellationToken);
                return TypedResults.Ok(response);
            }
        );
        login.WithName("LoginUser");
        login.WithSummary("Sign in and get a JWT access token");
        login.ProducesProblem(StatusCodes.Status401Unauthorized);

        RouteHandlerBuilder me = group.MapGet(
            pattern: "/me",
            handler: static async Task<Ok<UserResponse>>(IMediator mediator, CancellationToken cancellationToken) =>
            {
                UserResponse user = await mediator.Send(new GetCurrentUserQuery(), cancellationToken);
                return TypedResults.Ok(user);
            }
        );
        me.WithName("GetCurrentUser");
        me.WithSummary("The signed-in user");
        me.RequireAuthorization();
        me.ProducesProblem(StatusCodes.Status401Unauthorized);
        return app;
    }
}