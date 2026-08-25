using LightAppFire.Abstractions.Idempotency;
using Microsoft.Extensions.Caching.Memory;

namespace LightAppFire.Hosting.Idempotency;

/// <summary>
/// In-memory idempotency store suitable for single-instance deployments.
/// </summary>
public sealed class MemoryIdempotencyStore(IMemoryCache memoryCache) : IIdempotencyStore
{
    /// <inheritdoc />
    public Task<IdempotencyRecord?> GetAsync(string key, CancellationToken cancellationToken = default)
    {
        memoryCache.TryGetValue(key, out IdempotencyRecord? record);
        return Task.FromResult(record);
    }

    /// <inheritdoc />
    public Task StoreAsync(
        string key,
        IdempotencyRecord record,
        TimeSpan retention,
        CancellationToken cancellationToken = default)
    {
        memoryCache.Set(key, record, retention);
        return Task.CompletedTask;
    }
}
