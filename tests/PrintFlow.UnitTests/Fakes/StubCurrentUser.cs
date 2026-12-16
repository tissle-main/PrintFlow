using PrintFlow.Application.Abstractions;
using PrintFlow.Domain.Users;

namespace PrintFlow.UnitTests.Fakes;

internal sealed class StubCurrentUser(Guid? userId, UserRole? role) : ICurrentUser
{
    #region Static
    public static StubCurrentUser Anonymous { get; } = new(userId: null, role: null);
    #endregion

    #region ICurrentUser
    public Guid? UserId { get; } = userId;
    public UserRole? Role { get; } = role;
    #endregion
}