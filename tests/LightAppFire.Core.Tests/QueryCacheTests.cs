using LightAppFire.Abstractions;
using LightAppFire.Application.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace LightAppFire.Core.Tests;

public sealed class MemoryQueryCacheTests
{
    [Fact]
    public void InvalidateRegion_removes_all_tracked_keys()
    {
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var cache = new MemoryQueryCache(memoryCache);

        cache.Set("catalog:products:1", Result<string>.Success("one"), TimeSpan.FromMinutes(1), "catalog:products");
        cache.Set("catalog:products:2", Result<string>.Success("two"), TimeSpan.FromMinutes(1), "catalog:products");

        Assert.True(cache.TryGet<Result<string>>("catalog:products:1", out _));
        Assert.True(cache.TryGet<Result<string>>("catalog:products:2", out _));

        cache.InvalidateRegion("catalog:products");

        Assert.False(cache.TryGet<Result<string>>("catalog:products:1", out _));
        Assert.False(cache.TryGet<Result<string>>("catalog:products:2", out _));
    }
}

public sealed class MediatorResponseEvaluatorTests
{
    [Fact]
    public void IsSuccess_returns_true_only_for_successful_results()
    {
        Assert.True(MediatorResponseEvaluator.IsSuccess(Result.Success()));
        Assert.True(MediatorResponseEvaluator.IsSuccess(Result<string>.Success("ok")));
        Assert.False(MediatorResponseEvaluator.IsSuccess(Result.Failure("error", "failed")));
        Assert.False(MediatorResponseEvaluator.IsSuccess(Result<string>.Failure("error", "failed")));
    }
}
