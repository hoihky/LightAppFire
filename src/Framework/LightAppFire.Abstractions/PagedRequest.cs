namespace LightAppFire.Abstractions;

/// <summary>
/// Standard pagination parameters for list queries.
/// </summary>
/// <param name="Page">One-based page number.</param>
/// <param name="PageSize">Number of items per page.</param>
public sealed record PagedRequest(int Page = 1, int PageSize = 20)
{
    /// <summary>Number of items to skip.</summary>
    public int Skip => Math.Max(Page - 1, 0) * PageSize;
}
