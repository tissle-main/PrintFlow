using Mediator;
using PrintFlow.Application.Users;

namespace PrintFlow.Application.Auth;

public sealed record GetCurrentUserQuery : IQuery<UserResponse>;