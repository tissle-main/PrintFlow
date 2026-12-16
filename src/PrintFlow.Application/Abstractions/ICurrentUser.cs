using PrintFlow.Domain.Users;

namespace PrintFlow.Application.Abstractions;

public interface ICurrentUser
{
    public abstract Guid? UserId { get; }
    public abstract UserRole? Role { get; }
}