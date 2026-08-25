namespace LightAppFire.Abstractions.Caching;

/// <summary>
/// Stores and invalidates cached mediator query responses.
/// </summary>
public interface IQueryCache
{
    /// <summary>Attempts to retrieve a cached response.</summary>
    bool TryGet<TResponse>(string cacheKey, out TResponse? response);

    /// <summary>Stores a successful query response.</summary>
    void Set<TResponse>(string cacheKey, TResponse response, TimeSpan duration, string cacheRegion);

    /// <summary>Removes all entries belonging to a cache region.</summary>
    void InvalidateRegion(string cacheRegion);
}
