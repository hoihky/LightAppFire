using LightAppFire.Modules.Catalog.Application.Mappings;
using LightAppFire.Modules.Catalog.Domain.Entities;

namespace LightAppFire.Modules.Catalog.Application.Mappings;

/// <summary>
/// Maps domain products to application read models.
/// </summary>
public static class ProductProjection
{
    /// <summary>Projects a domain product into an application read model.</summary>
    public static ProductReadModel ToReadModel(this Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductReadModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
        };
    }
}
