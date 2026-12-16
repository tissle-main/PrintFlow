using System.Security.Claims;

namespace PrintFlow.Representation.Services;

internal static class RoleNames
{
    public static string Display(UserRole role)
    {
        return role switch
        {
            UserRole.User => "Користувач",
            UserRole.Operator => "Оператор",
            UserRole.Admin => "Адміністратор",
            _ => role.ToString(),
        };
    }
    public static string Display(ClaimsPrincipal user)
    {
        string? value = user.FindFirst(JwtAuthenticationStateProvider.RoleClaim)?.Value;
        return Enum.TryParse(value, out UserRole role) ? Display(role) : "";
    }
}