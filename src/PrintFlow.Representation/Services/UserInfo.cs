namespace PrintFlow.Representation.Services;

public sealed record UserInfo(Guid Id, string Email, UserRole Role, DateTimeOffset CreatedAt);