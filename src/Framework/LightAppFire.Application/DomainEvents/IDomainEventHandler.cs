using LightAppFire.Core.Domain;

namespace LightAppFire.Application.DomainEvents;

/// <summary>
/// Handles a specific domain event type after persistence succeeds.
/// </summary>
/// <typeparam name="TDomainEvent">Domain event type.</typeparam>
public interface IDomainEventHandler<in TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    /// <summary>Handles the domain event.</summary>
    Task HandleAsync(TDomainEvent domainEvent, CancellationToken cancellationToken = default);
}
