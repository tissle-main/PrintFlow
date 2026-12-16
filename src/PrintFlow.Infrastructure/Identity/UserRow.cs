namespace PrintFlow.Infrastructure.Identity;

internal sealed record UserRow(Guid Id, string? Email, Guid RoleId, DateTimeOffset CreatedAt);