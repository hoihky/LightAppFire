namespace LightAppFire.Core.Domain;

/// <summary>
/// Exposes domain events collected on an aggregate root.
/// </summary>
public interface IHasDomainEvents
{
    /// <summary>Pending domain events.</summary>
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    /// <summary>Clears pending domain events after dispatch.</summary>
    void ClearDomainEvents();
}
