using LightAppFire.Core.Domain;

namespace LightAppFire.Modules.Catalog.Domain.Events;

/// <summary>
/// Raised when a new product is created.
/// </summary>
public sealed record ProductCreatedDomainEvent(
    Guid ProductId,
    string Name,
    decimal Price,
    DateTimeOffset OccurredOn) : IDomainEvent;
