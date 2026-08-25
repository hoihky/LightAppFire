namespace LightAppFire.Abstractions;

/// <summary>
/// Tracks pending persistence operations for a unit of work scope.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Persists all pending changes.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>Begins a logical transaction scope.</summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>Commits the active transaction and persists changes.</summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>Rolls back the active transaction.</summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
