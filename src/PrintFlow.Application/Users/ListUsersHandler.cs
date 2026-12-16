using Mediator;
using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Common;
using PrintFlow.Domain.Users;

namespace PrintFlow.Application.Users;

public sealed class ListUsersHandler(
    ICurrentUser thisCurrentUser,
    IIdentityService thisIdentityService
) : IQueryHandler<ListUsersQuery, PagedResponse<UserResponse>>
{
    #region IQueryHandler<ListUsersQuery, PagedResponse<UserResponse>>
    public async ValueTask<PagedResponse<UserResponse>> Handle(ListUsersQuery query, CancellationToken cancellationToken)
    {
        thisCurrentUser.RequireRole(UserRole.Admin);
        Paging.Validate(query.Page, query.PageSize);
        return await thisIdentityService.ListUsersAsync(query.Page, query.PageSize, cancellationToken);
    }
    #endregion
}