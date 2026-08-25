using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Caching;
using LightAppFire.Abstractions.Configuration;
using LightAppFire.Modules.Catalog.Application.Dtos;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Queries;

/// <summary>
/// Lists catalog products with pagination.
/// </summary>
public sealed record ListProductsQuery(int Page = 1, int PageSize = 20)
    : IRequest<Result<PagedResult<ProductDto>>>, ICacheableQuery, ICacheRegionProvider
{
    /// <inheritdoc />
    public string CacheKey => $"catalog:products:page:{Page}:size:{PageSize}";

    /// <inheritdoc />
    public TimeSpan CacheDuration => TimeSpan.FromSeconds(30);

    /// <inheritdoc />
    public string CacheRegion => CatalogCacheRegions.Products;
}
