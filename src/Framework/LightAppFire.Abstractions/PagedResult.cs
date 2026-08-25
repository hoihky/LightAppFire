namespace LightAppFire.Abstractions;

/// <summary>
/// Paginated query result.
/// </summary>
/// <typeparam name="T">Item type.</typeparam>
public sealed class PagedResult<T>
{
    /// <summary>Items in the current page.</summary>
    public required IReadOnlyList<T> Items { get; init; }

    /// <summary>One-based page number.</summary>
    public required int Page { get; init; }

    /// <summary>Page size.</summary>
    public required int PageSize { get; init; }

    /// <summary>Total number of items across all pages.</summary>
    public required int TotalCount { get; init; }

    /// <summary>Total number of pages.</summary>
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
