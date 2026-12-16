using PrintFlow.Application.Errors;

namespace PrintFlow.Application.Common;

public static class Paging
{
    public const int MaxPageSize = 100;

    public static void Validate(int page, int pageSize)
    {
        Dictionary<string, string[]> errors = [];
        if(page < 1)
        {
            errors["page"] = ["Page must be 1 or greater."];
        }
        if(pageSize is < 1 or > MaxPageSize)
        {
            errors["pageSize"] = [$"Page size must be between 1 and {MaxPageSize}."];
        }
        if(errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }
}