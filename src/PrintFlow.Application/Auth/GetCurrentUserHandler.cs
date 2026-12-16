using Mediator;
using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Errors;
using PrintFlow.Application.Users;

namespace PrintFlow.Application.Auth;

public sealed class GetCurrentUserHandler(
    ICurrentUser thisCurrentUser,
    IIdentityService thisIdentityService
) : IQueryHandler<GetCurrentUserQuery, UserResponse>
{
    #region IQueryHandler<GetCurrentUserQuery, UserResponse>
    public async ValueTask<UserResponse> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        Guid userId = thisCurrentUser.RequireUserId();
        return await thisIdentityService.FindByIdAsync(
            userId: userId,
            cancellationToken: cancellationToken
        ) ?? throw new AuthenticationFailedException("The user no longer exists.");
    }
    #endregion
}