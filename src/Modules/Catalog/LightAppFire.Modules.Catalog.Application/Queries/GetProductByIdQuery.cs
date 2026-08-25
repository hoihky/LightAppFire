using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Caching;
using LightAppFire.Modules.Catalog.Application.Dtos;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Queries;

/// <summary>
/// Retrieves a single product by identifier.
/// </summary>
public sealed record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductDto>>, ICacheableQuery, ICacheRegionProvider
{
    /// <inheritdoc />
    public string CacheKey => $"catalog:product:{Id}";

    /// <inheritdoc />
    public TimeSpan CacheDuration => TimeSpan.FromSeconds(60);

    /// <inheritdoc />
    public string CacheRegion => CatalogCacheRegions.Products;
}
