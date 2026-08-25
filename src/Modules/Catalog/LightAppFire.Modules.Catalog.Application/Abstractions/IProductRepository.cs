using LightAppFire.Modules.Catalog.Domain.Entities;

namespace LightAppFire.Modules.Catalog.Application.Abstractions;

/// <summary>
/// Persistence port for catalog products.
/// </summary>
public interface IProductRepository
{
    /// <summary>Adds a new product to the store.</summary>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Finds a product by identifier.</summary>
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Returns a page of products and the total count.</summary>
    Task<(IReadOnlyList<Product> Items, int TotalCount)> ListAsync(
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    /// <summary>Updates an existing product.</summary>
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes a product by identifier.</summary>
    Task<bool> DeleteAsync(Guid id, DateTimeOffset deletedAtUtc, CancellationToken cancellationToken = default);
}
