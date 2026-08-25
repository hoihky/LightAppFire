using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Caching;
using LightAppFire.Modules.Catalog.Application.Dtos;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Commands;

/// <summary>
/// Creates a new catalog product.
/// </summary>
/// <param name="Name">Product display name.</param>
/// <param name="Price">Unit price; must be zero or greater.</param>
public sealed record CreateProductCommand(string Name, decimal Price)
    : IRequest<Result<ProductDto>>, ITransactionalRequest, ICacheRegionProvider
{
    /// <inheritdoc />
    public string CacheRegion => CatalogCacheRegions.Products;
}
