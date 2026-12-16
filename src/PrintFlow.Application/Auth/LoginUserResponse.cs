using PrintFlow.Application.Users;

namespace PrintFlow.Application.Auth;

public sealed record LoginUserResponse(string AccessToken, DateTimeOffset ExpiresAt, UserResponse User);