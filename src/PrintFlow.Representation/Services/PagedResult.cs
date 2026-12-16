namespace PrintFlow.Representation.Services;

internal sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);