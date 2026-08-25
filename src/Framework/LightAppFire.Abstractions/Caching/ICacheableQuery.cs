namespace LightAppFire.Abstractions.Caching;

/// <summary>
/// Marks a mediator query whose successful response may be cached.
/// </summary>
public interface ICacheableQuery
{
    /// <summary>Unique cache entry key.</summary>
    string CacheKey { get; }

    /// <summary>Absolute cache lifetime for this query.</summary>
    TimeSpan CacheDuration { get; }
}
