using System.Globalization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Users;

namespace PrintFlow.Api.Authentication;

internal sealed class AccessTokenIssuer(
    IOptions<JwtOptions> thisOptions,
    TimeProvider thisTimeProvider
) : IAccessTokenIssuer
{
    #region Static
    private static readonly JsonWebTokenHandler TokenHandler = new();
    #endregion

    #region IAccessTokenIssuer
    public AccessToken Issue(UserResponse user)
    {
        JwtOptions options = thisOptions.Value;
        DateTimeOffset now = thisTimeProvider.GetUtcNow();
        DateTimeOffset expiresAt = now + options.AccessTokenLifetime;
        SecurityTokenDescriptor descriptor = new()
        {
            Issuer = options.Issuer,
            Audience = options.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            SigningCredentials = new SigningCredentials(options.CreateSigningKey(), SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString("D", CultureInfo.InvariantCulture),
                [JwtRegisteredClaimNames.Email] = user.Email,
                [AccessTokenClaims.Role] = user.Role.ToString(),
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture),
            },
        };
        string token = TokenHandler.CreateToken(descriptor);
        return new AccessToken(token, expiresAt);
    }
    #endregion
}