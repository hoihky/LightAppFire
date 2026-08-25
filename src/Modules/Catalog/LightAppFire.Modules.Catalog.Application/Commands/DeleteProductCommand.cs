using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Caching;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Commands;

/// <summary>
/// Deletes a catalog product.
/// </summary>
public sealed record DeleteProductCommand(Guid Id) : IRequest<Result>, ITransactionalRequest, ICacheRegionProvider
{
    /// <inheritdoc />
    public string CacheRegion => CatalogCacheRegions.Products;
}
