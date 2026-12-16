using Mediator;
using PrintFlow.Application.Common;

namespace PrintFlow.Application.Users;

public sealed record ListUsersQuery(int Page, int PageSize) : IQuery<PagedResponse<UserResponse>>;