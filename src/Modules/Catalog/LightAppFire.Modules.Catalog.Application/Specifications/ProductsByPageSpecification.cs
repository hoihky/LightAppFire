using LightAppFire.Modules.Catalog.Domain.Entities;
using LightAppFire.Core.Specifications;

namespace LightAppFire.Modules.Catalog.Application.Specifications;

/// <summary>
/// Lists products ordered by name with pagination.
/// </summary>
public sealed class ProductsByPageSpecification : Specification<Product>
{
    /// <summary>Creates a paginated product specification.</summary>
    public ProductsByPageSpecification(int skip, int take)
    {
        ApplyOrderBy(product => product.Name);
        ApplyPaging(skip, take);
    }
}
