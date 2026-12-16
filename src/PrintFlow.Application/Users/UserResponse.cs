using PrintFlow.Domain.Users;

namespace PrintFlow.Application.Users;

public sealed record UserResponse(Guid Id, string Email, UserRole Role, DateTimeOffset CreatedAt);