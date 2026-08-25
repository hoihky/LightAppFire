using LightAppFire.Abstractions.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace LightAppFire.Application.Caching;

/// <summary>
/// In-memory implementation of <see cref="IQueryCache"/> with region tracking.
/// </summary>
public sealed class MemoryQueryCache(IMemoryCache memoryCache) : IQueryCache
{
    private readonly object _regionLock = new();
    private readonly Dictionary<string, HashSet<string>> _regionKeys = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public bool TryGet<TResponse>(string cacheKey, out TResponse? response)
    {
        if (memoryCache.TryGetValue(cacheKey, out TResponse? cached))
        {
            response = cached;
            return true;
        }

        response = default;
        return false;
    }

    /// <inheritdoc />
    public void Set<TResponse>(string cacheKey, TResponse response, TimeSpan duration, string cacheRegion)
    {
        memoryCache.Set(cacheKey, response, duration);
        TrackRegionKey(cacheRegion, cacheKey);
    }

    /// <inheritdoc />
    public void InvalidateRegion(string cacheRegion)
    {
        HashSet<string> keys;

        lock (_regionLock)
        {
            if (!_regionKeys.TryGetValue(cacheRegion, out keys!))
                return;

            _regionKeys.Remove(cacheRegion);
        }

        foreach (var key in keys)
            memoryCache.Remove(key);
    }

    private void TrackRegionKey(string cacheRegion, string cacheKey)
    {
        lock (_regionLock)
        {
            if (!_regionKeys.TryGetValue(cacheRegion, out var keys))
            {
                keys = new HashSet<string>(StringComparer.Ordinal);
                _regionKeys[cacheRegion] = keys;
            }

            keys.Add(cacheKey);
        }
    }
}
