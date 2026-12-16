using Mediator;
using Microsoft.AspNetCore.Http.HttpResults;
using PrintFlow.Api.Authentication;
using PrintFlow.Api.Contracts;
using PrintFlow.Application.Common;
using PrintFlow.Application.Users;

namespace PrintFlow.Api.Endpoints;

internal static class AdminUserEndpoints
{
    private const int DefaultPageSize = 20;

    public static IEndpointRouteBuilder MapAdminUserEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/admin/users").WithTags("Users");
        group.RequireAuthorization(AuthorizationPolicies.Admin);
        group.ProducesProblem(StatusCodes.Status401Unauthorized);
        group.ProducesProblem(StatusCodes.Status403Forbidden);

        RouteHandlerBuilder list = group.MapGet(
            pattern: "/",
            handler: static async Task<Ok<PagedResponse<UserResponse>>>(int? page, int? pageSize, IMediator mediator, CancellationToken cancellationToken) =>
            {
                ListUsersQuery query = new(page ?? 1, pageSize ?? DefaultPageSize);
                PagedResponse<UserResponse> users = await mediator.Send(query, cancellationToken);
                return TypedResults.Ok(users);
            }
        );
        list.WithName("ListUsers");
        list.WithSummary("List users with their roles");
        list.ProducesValidationProblem();

        RouteHandlerBuilder changeRole = group.MapPatch(
            pattern: "/{id:guid}/role",
            handler: static async Task<Ok<UserResponse>>(Guid id, ChangeUserRoleRequest request, IMediator mediator, CancellationToken cancellationToken) =>
            {
                UserResponse user = await mediator.Send(new ChangeUserRoleCommand(id, request.Role), cancellationToken);
                return TypedResults.Ok(user);
            }
        );
        changeRole.WithName("ChangeUserRole");
        changeRole.WithSummary("Change a user's role");
        changeRole.ProducesValidationProblem();
        changeRole.ProducesProblem(StatusCodes.Status404NotFound);
        changeRole.ProducesProblem(StatusCodes.Status409Conflict);
        return app;
    }
}