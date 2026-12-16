using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Users;

namespace PrintFlow.UnitTests.Fakes;

internal sealed class StubAccessTokenIssuer(DateTimeOffset thisExpiresAt) : IAccessTokenIssuer
{
    #region IAccessTokenIssuer
    public AccessToken Issue(UserResponse user)
    {
        return new AccessToken($"token-for-{user.Id}", thisExpiresAt);
    }
    #endregion
}