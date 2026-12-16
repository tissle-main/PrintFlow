using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Errors;
using PrintFlow.Domain.Users;

namespace PrintFlow.Application.Users;

public static class CurrentUserExtensions
{
    public static Guid RequireUserId(this ICurrentUser currentUser)
    {
        return currentUser.UserId ?? throw new AuthenticationFailedException("The request is not authenticated.");
    }
    public static void RequireRole(this ICurrentUser currentUser, UserRole role)
    {
        currentUser.RequireUserId();
        if(currentUser.Role != role)
        {
            throw new ForbiddenException();
        }
    }
}