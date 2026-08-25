namespace LightAppFire.Abstractions.Configuration;

/// <summary>
/// Mediator query response caching settings.
/// </summary>
public sealed class QueryCachingOptions
{
    /// <summary>When false, query cache middleware is bypassed.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Default cache duration in seconds when a query does not specify one.</summary>
    public int DefaultDurationSeconds { get; set; } = 60;
}
