namespace PrintFlow.Representation.Services;

internal sealed record LoginResult(string AccessToken, DateTimeOffset ExpiresAt, UserInfo User);