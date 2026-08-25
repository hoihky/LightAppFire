using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Caching;
using LightAppFire.Modules.Catalog.Application.Dtos;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Commands;

/// <summary>
/// Updates an existing catalog product.
/// </summary>
public sealed record UpdateProductCommand(Guid Id, string Name, decimal Price)
    : IRequest<Result<ProductDto>>, ITransactionalRequest, ICacheRegionProvider
{
    /// <inheritdoc />
    public string CacheRegion => CatalogCacheRegions.Products;
}
