using PrintFlow.Application.Users;

namespace PrintFlow.Application.Abstractions;

public interface IAccessTokenIssuer
{
    public abstract AccessToken Issue(UserResponse user);
}