using LightAppFire.Abstractions.Idempotency;
using LightAppFire.Hosting.Idempotency;
using Microsoft.Extensions.Caching.Memory;

namespace LightAppFire.Core.Tests;

public sealed class MemoryIdempotencyStoreTests
{
    [Fact]
    public async Task StoreAsync_and_GetAsync_round_trip_record()
    {
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var store = new MemoryIdempotencyStore(memoryCache);
        var record = new IdempotencyRecord(
            StatusCodes.Status201Created,
            "application/json",
            "{\"id\":\"123\"}"u8.ToArray());

        await store.StoreAsync("key-1", record, TimeSpan.FromMinutes(5));
        var stored = await store.GetAsync("key-1");

        Assert.NotNull(stored);
        Assert.Equal(StatusCodes.Status201Created, stored!.StatusCode);
    }
}
