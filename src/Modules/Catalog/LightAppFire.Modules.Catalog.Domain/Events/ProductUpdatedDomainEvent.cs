using LightAppFire.Core.Domain;

namespace LightAppFire.Modules.Catalog.Domain.Events;

/// <summary>
/// Raised when a product is updated.
/// </summary>
public sealed record ProductUpdatedDomainEvent(
    Guid ProductId,
    string Name,
    decimal Price,
    DateTimeOffset OccurredOn) : IDomainEvent;
