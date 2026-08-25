using LightAppFire.Core.Domain;

namespace LightAppFire.Application.DomainEvents;

/// <summary>
/// Dispatches domain events to registered handlers after commit.
/// </summary>
public interface IDomainEventDispatcher
{
    /// <summary>Dispatches the supplied domain events.</summary>
    Task DispatchAsync(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken cancellationToken = default);
}
