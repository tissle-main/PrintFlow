using Mediator;
using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Errors;
using PrintFlow.Domain.Users;

namespace PrintFlow.Application.Users;

public sealed class ChangeUserRoleHandler(
    ICurrentUser thisCurrentUser,
    IIdentityService thisIdentityService
) : ICommandHandler<ChangeUserRoleCommand, UserResponse>
{
    #region ICommandHandler<ChangeUserRoleCommand, UserResponse>
    public async ValueTask<UserResponse> Handle(ChangeUserRoleCommand command, CancellationToken cancellationToken)
    {
        thisCurrentUser.RequireRole(UserRole.Admin);
        if(!Enum.IsDefined(command.Role))
        {
            throw new RequestValidationException(new Dictionary<string, string[]>
            {
                ["role"] = ["Unknown role."],
            });
        }

        //Prevents an administrator from locking everyone out by demoting themselves.
        if(command.UserId == thisCurrentUser.UserId)
        {
            throw new ConflictException("Administrators cannot change their own role.");
        }
        return await thisIdentityService.ChangeRoleAsync(
            userId: command.UserId,
            role: command.Role,
            cancellationToken: cancellationToken
        ) ?? throw new NotFoundException($"User '{command.UserId}' was not found.");
    }
    #endregion
}