using LightAppFire.Abstractions;

namespace LightAppFire.Core;

/// <summary>
/// Aggregate root with audit and soft-delete metadata.
/// </summary>
/// <typeparam name="TId">Identifier type.</typeparam>
public abstract class AuditableAggregateRoot<TId> : AggregateRoot<TId>, IAuditableEntity, ISoftDeletable
    where TId : notnull
{
    /// <inheritdoc />
    public DateTimeOffset CreatedAt { get; set; }

    /// <inheritdoc />
    public string CreatedBy { get; set; } = "system";

    /// <inheritdoc />
    public DateTimeOffset? ModifiedAt { get; set; }

    /// <inheritdoc />
    public string? ModifiedBy { get; set; }

    /// <inheritdoc />
    public bool IsDeleted { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? DeletedAt { get; set; }

    /// <summary>Marks the aggregate as soft-deleted.</summary>
    public void MarkAsDeleted(DateTimeOffset deletedAtUtc)
    {
        IsDeleted = true;
        DeletedAt = deletedAtUtc;
    }
}
