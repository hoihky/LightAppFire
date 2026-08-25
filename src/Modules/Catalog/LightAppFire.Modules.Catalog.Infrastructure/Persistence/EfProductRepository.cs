using LightAppFire.Modules.Catalog.Application.Abstractions;
using LightAppFire.Modules.Catalog.Application.Specifications;
using LightAppFire.Modules.Catalog.Domain.Entities;
using LightAppFire.Infrastructure.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LightAppFire.Modules.Catalog.Infrastructure.Persistence;

/// <summary>
/// EF Core implementation of <see cref="IProductRepository"/>.
/// </summary>
public sealed class EfProductRepository : EfRepository<Product, Guid, CatalogDbContext>, IProductRepository
{
    /// <summary>Creates the repository.</summary>
    public EfProductRepository(CatalogDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public Task AddAsync(Product product, CancellationToken cancellationToken = default) =>
        AddEntityAsync(product, cancellationToken);

    /// <inheritdoc />
    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        FindByIdAsync(id, cancellationToken);

    /// <inheritdoc />
    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> ListAsync(
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsQueryable();
        var totalCount = await query.CountAsync(cancellationToken).ConfigureAwait(false);

        var specification = new ProductsByPageSpecification(skip, take);
        var items = await SpecificationEvaluator
            .Apply(query, specification)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return (items, totalCount);
    }

    /// <inheritdoc />
    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        DbSet.Update(product);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(
        Guid id,
        DateTimeOffset deletedAtUtc,
        CancellationToken cancellationToken = default)
    {
        var product = await FindByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (product is null)
            return false;

        product.Delete(deletedAtUtc);
        DbSet.Update(product);
        return true;
    }
}
