using PrintFlow.Domain.Users;

namespace PrintFlow.Infrastructure.Identity;

internal static class RoleIds
{
    public static readonly Guid User = new("0b1e5a52-6c1f-4a3e-9d2b-5f0c7e8a1001");
    public static readonly Guid Operator = new("0b1e5a52-6c1f-4a3e-9d2b-5f0c7e8a1002");
    public static readonly Guid Admin = new("0b1e5a52-6c1f-4a3e-9d2b-5f0c7e8a1003");

    public static Guid For(UserRole role)
    {
        return role switch
        {
            UserRole.User => User,
            UserRole.Operator => Operator,
            UserRole.Admin => Admin,
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, message: null),
        };
    }
    public static UserRole ToRole(Guid roleId)
    {
        if(roleId == Operator)
        {
            return UserRole.Operator;
        }
        if(roleId == Admin)
        {
            return UserRole.Admin;
        }
        return UserRole.User;
    }
}