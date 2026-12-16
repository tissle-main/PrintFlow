using Mediator;
using PrintFlow.Domain.Users;

namespace PrintFlow.Application.Users;

public sealed record ChangeUserRoleCommand(Guid UserId, UserRole Role) : ICommand<UserResponse>;