namespace PrintFlow.Application.Errors;

public sealed class ForbiddenException() : Exception("The current user is not allowed to perform this action.");