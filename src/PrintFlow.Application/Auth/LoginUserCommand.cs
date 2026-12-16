using Mediator;

namespace PrintFlow.Application.Auth;

public sealed record LoginUserCommand(string Email, string Password) : ICommand<LoginUserResponse>;