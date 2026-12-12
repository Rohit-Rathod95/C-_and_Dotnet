namespace EcommerceApp.DTOs.Common;

/// <summary>Contains one page of results and its pagination metadata.</summary>
/// <typeparam name="T">The type of each result item.</typeparam>
public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
