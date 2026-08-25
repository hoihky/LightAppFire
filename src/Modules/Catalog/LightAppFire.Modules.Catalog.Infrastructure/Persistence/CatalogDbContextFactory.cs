using LightAppFire.Application.DomainEvents;
using LightAppFire.Core.Domain;
using LightAppFire.Infrastructure.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Logging.Abstractions;

namespace LightAppFire.Modules.Catalog.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for EF Core migrations tooling.
/// </summary>
public sealed class CatalogDbContextFactory : IDesignTimeDbContextFactory<CatalogDbContext>
{
    /// <inheritdoc />
    public CatalogDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CatalogDbContext>();
        optionsBuilder.UseSqlite("Data Source=catalog.db");

        return new CatalogDbContext(
            optionsBuilder.Options,
            new DesignTimeDomainEventDispatcher(),
            NullLogger<BaseDbContext>.Instance);
    }

    private sealed class DesignTimeDomainEventDispatcher : IDomainEventDispatcher
    {
        public Task DispatchAsync(
            IReadOnlyCollection<IDomainEvent> domainEvents,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
