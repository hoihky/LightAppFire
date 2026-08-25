using LightAppFire.Abstractions;
using LightAppFire.Core;
using Microsoft.EntityFrameworkCore;

namespace LightAppFire.Infrastructure.EntityFrameworkCore;

/// <summary>
/// Generic repository base for EF Core-backed aggregates.
/// </summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
/// <typeparam name="TId">Identifier type.</typeparam>
/// <typeparam name="TContext">DbContext type.</typeparam>
public abstract class EfRepository<TEntity, TId, TContext>
    where TEntity : Entity<TId>
    where TId : notnull
    where TContext : BaseDbContext
{
    /// <summary>Creates a repository bound to the supplied context.</summary>
    protected EfRepository(TContext context) =>
        Context = context ?? throw new ArgumentNullException(nameof(context));

    /// <summary>Database context.</summary>
    protected TContext Context { get; }

    /// <summary>Entity set.</summary>
    protected DbSet<TEntity> DbSet => Context.Set<TEntity>();

    /// <summary>Adds a new entity.</summary>
    protected Task AddEntityAsync(TEntity entity, CancellationToken cancellationToken) =>
        DbSet.AddAsync(entity, cancellationToken).AsTask();

    /// <summary>Finds an entity by identifier.</summary>
    protected Task<TEntity?> FindByIdAsync(TId id, CancellationToken cancellationToken) =>
        DbSet.FirstOrDefaultAsync(entity => entity.Id.Equals(id), cancellationToken);
}
