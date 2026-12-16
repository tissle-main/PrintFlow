using Mediator;
using PrintFlow.Application.Users;

namespace PrintFlow.Application.Auth;

public sealed record RegisterUserCommand(string Email, string Password) : ICommand<UserResponse>;