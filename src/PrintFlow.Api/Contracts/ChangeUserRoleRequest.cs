using PrintFlow.Domain.Users;

namespace PrintFlow.Api.Contracts;

internal sealed record ChangeUserRoleRequest(UserRole Role);