using System.Net;

namespace PrintFlow.Representation.Services;

public sealed class ApiRequestException(
    string message,
    HttpStatusCode statusCode,
    IReadOnlyList<string> details
) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public IReadOnlyList<string> Details { get; } = details;
}