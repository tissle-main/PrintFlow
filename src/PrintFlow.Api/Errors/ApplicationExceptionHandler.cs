using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PrintFlow.Application.Errors;

namespace PrintFlow.Api.Errors;

internal sealed class ApplicationExceptionHandler(IProblemDetailsService thisProblemDetailsService) : IExceptionHandler
{
    #region Static
    private static ProblemDetails Create(int status, string title, string detail)
    {
        return new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
        };
    }
    private static ProblemDetails? ToProblem(Exception exception)
    {
        return exception switch
        {
            RequestValidationException validation => new HttpValidationProblemDetails(new Dictionary<string, string[]>(validation.Errors))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation failed",
                Detail = validation.Message,
            },
            BadHttpRequestException badRequest => Create(badRequest.StatusCode, "Bad request", badRequest.Message),
            AuthenticationFailedException => Create(StatusCodes.Status401Unauthorized, "Unauthorized", exception.Message),
            ForbiddenException => Create(StatusCodes.Status403Forbidden, "Forbidden", exception.Message),
            NotFoundException => Create(StatusCodes.Status404NotFound, "Not found", exception.Message),
            ConflictException => Create(StatusCodes.Status409Conflict, "Conflict", exception.Message),
            _ => null,
        };
    }
    #endregion

    #region IExceptionHandler
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = ToProblem(exception);
        if(problem?.Status is not int status)
        {
            return false;
        }
        httpContext.Response.StatusCode = status;
        ProblemDetailsContext context = new()
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        };
        return await thisProblemDetailsService.TryWriteAsync(context);
    }
    #endregion
}