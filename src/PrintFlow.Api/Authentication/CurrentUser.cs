using System.Globalization;
using Microsoft.IdentityModel.JsonWebTokens;
using PrintFlow.Application.Abstractions;
using PrintFlow.Domain.Users;

namespace PrintFlow.Api.Authentication;

internal sealed class CurrentUser(IHttpContextAccessor thisHttpContextAccessor) : ICurrentUser
{
    #region Instance
    private string? FindClaim(string type)
    {
        return thisHttpContextAccessor.HttpContext?.User.FindFirst(type)?.Value;
    }
    #endregion

    #region ICurrentUser
    public Guid? UserId
    {
        get
        {
            string? value = this.FindClaim(JwtRegisteredClaimNames.Sub);
            return Guid.TryParse(value, CultureInfo.InvariantCulture, out Guid id) ? id : null;
        }
    }
    public UserRole? Role
    {
        get
        {
            string? value = this.FindClaim(AccessTokenClaims.Role);
            return Enum.TryParse(value, out UserRole role) ? role : null;
        }
    }
    #endregion
}