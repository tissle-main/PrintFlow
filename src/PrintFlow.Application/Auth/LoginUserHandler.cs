using Mediator;
using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Errors;
using PrintFlow.Application.Users;

namespace PrintFlow.Application.Auth;

public sealed class LoginUserHandler(
    IIdentityService thisIdentityService,
    IAccessTokenIssuer thisAccessTokenIssuer
) : ICommandHandler<LoginUserCommand, LoginUserResponse>
{
    #region ICommandHandler<LoginUserCommand, LoginUserResponse>
    public async ValueTask<LoginUserResponse> Handle(LoginUserCommand command, CancellationToken cancellationToken)
    {
        if(string.IsNullOrWhiteSpace(command.Email))
        {
            throw new AuthenticationFailedException("Invalid email or password.");
        }
        UserResponse user = await thisIdentityService.FindByCredentialsAsync(
            email: command.Email.Trim(),
            password: command.Password,
            cancellationToken: cancellationToken
        ) ?? throw new AuthenticationFailedException("Invalid email or password.");

        AccessToken token = thisAccessTokenIssuer.Issue(user);
        return new LoginUserResponse(token.Value, token.ExpiresAt, user);
    }
    #endregion
}