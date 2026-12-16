using Mediator;
using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Errors;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;

namespace PrintFlow.Application.Auth;

public sealed class RegisterUserHandler(IIdentityService thisIdentityService) : ICommandHandler<RegisterUserCommand, UserResponse>
{
    #region ICommandHandler<RegisterUserCommand, UserResponse>
    public async ValueTask<UserResponse> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        Dictionary<string, string[]> errors = [];
        if(string.IsNullOrWhiteSpace(command.Email))
        {
            errors["email"] = ["Email is required."];
        }
        if(string.IsNullOrEmpty(command.Password))
        {
            errors["password"] = ["Password is required."];
        }
        if(errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        //Self-registration always creates a regular user; only an administrator can grant other roles.
        return await thisIdentityService.CreateUserAsync(command.Email.Trim(), command.Password, UserRole.User, cancellationToken);
    }
    #endregion
}