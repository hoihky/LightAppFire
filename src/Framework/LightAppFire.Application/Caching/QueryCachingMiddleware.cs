using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Caching;
using LightAppFire.Abstractions.Configuration;
using LightMediator;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LightAppFire.Application.Caching;

/// <summary>
/// Caches successful query responses and invalidates cache regions after successful commands.
/// </summary>
public sealed class QueryCachingMiddleware<TRequest, TResponse>(
    IQueryCache queryCache,
    IOptions<LightAppFireOptions> options,
    ILogger<QueryCachingMiddleware<TRequest, TResponse>> logger)
    : IRequestMiddleware<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> InvokeAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var cachingOptions = options.Value.QueryCaching;

        if (cachingOptions.Enabled && request is ICacheableQuery cacheableQuery)
        {
            if (queryCache.TryGet<TResponse>(cacheableQuery.CacheKey, out var cached) && cached is not null)
            {
                logger.LogDebug("Query cache hit for key {CacheKey}", cacheableQuery.CacheKey);
                return cached;
            }

            var queryResponse = await next(cancellationToken).ConfigureAwait(false);

            if (MediatorResponseEvaluator.IsSuccess(queryResponse))
            {
                var duration = cacheableQuery.CacheDuration == TimeSpan.Zero
                    ? TimeSpan.FromSeconds(cachingOptions.DefaultDurationSeconds)
                    : cacheableQuery.CacheDuration;

                var region = request is ICacheRegionProvider regionProvider
                    ? regionProvider.CacheRegion
                    : "default";

                queryCache.Set(cacheableQuery.CacheKey, queryResponse, duration, region);
            }

            return queryResponse;
        }

        var response = await next(cancellationToken).ConfigureAwait(false);

        if (!cachingOptions.Enabled)
            return response;

        if (request is ITransactionalRequest && request is ICacheRegionProvider invalidator
            && MediatorResponseEvaluator.IsSuccess(response))
        {
            logger.LogDebug("Invalidating cache region {CacheRegion}", invalidator.CacheRegion);
            queryCache.InvalidateRegion(invalidator.CacheRegion);
        }

        return response;
    }
}
