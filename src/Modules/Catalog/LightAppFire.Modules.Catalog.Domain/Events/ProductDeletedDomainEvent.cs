using LightAppFire.Core.Domain;

namespace LightAppFire.Modules.Catalog.Domain.Events;

/// <summary>
/// Raised when a product is soft-deleted.
/// </summary>
public sealed record ProductDeletedDomainEvent(
    Guid ProductId,
    DateTimeOffset OccurredOn) : IDomainEvent;
