namespace PrintFlow.Application.Errors;

public sealed class NotFoundException(string message) : Exception(message);