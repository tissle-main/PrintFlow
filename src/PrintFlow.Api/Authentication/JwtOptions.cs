using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace PrintFlow.Api.Authentication;

internal sealed class JwtOptions
{
    #region Static
    public const string SectionName = "Jwt";
    public const int MinSigningKeyBytes = 32;
    #endregion

    #region Instance
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string SigningKey { get; set; } = "";
    public TimeSpan AccessTokenLifetime { get; set; } = TimeSpan.FromMinutes(60);

    public SymmetricSecurityKey CreateSigningKey()
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.SigningKey));
    }
    public bool IsValid()
    {
        return Encoding.UTF8.GetByteCount(this.SigningKey) >= MinSigningKeyBytes && this.AccessTokenLifetime > TimeSpan.Zero;
    }
    #endregion
}