namespace PrintFlow.Application.Errors;

public sealed class AuthenticationFailedException(string message) : Exception(message);