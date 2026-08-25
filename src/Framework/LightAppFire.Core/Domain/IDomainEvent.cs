namespace LightAppFire.Core.Domain;

/// <summary>
/// Marker for domain events raised by aggregate roots.
/// </summary>
public interface IDomainEvent
{
    /// <summary>UTC timestamp when the event occurred.</summary>
    DateTimeOffset OccurredOn { get; }
}
