using LightAppFire.Application.DomainEvents;
using LightAppFire.Infrastructure.EntityFrameworkCore;
using LightAppFire.Modules.Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LightAppFire.Modules.Catalog.Infrastructure.Persistence;

/// <summary>
/// Catalog module database context.
/// </summary>
public sealed class CatalogDbContext : BaseDbContext
{
    /// <summary>Creates a catalog database context.</summary>
    public CatalogDbContext(
        DbContextOptions<CatalogDbContext> options,
        IDomainEventDispatcher domainEventDispatcher,
        ILogger<BaseDbContext> logger)
        : base(options, domainEventDispatcher, logger)
    {
    }

    /// <summary>Catalog products.</summary>
    public DbSet<Product> Products => Set<Product>();
}
