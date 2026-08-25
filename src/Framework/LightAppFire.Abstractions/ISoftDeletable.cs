namespace LightAppFire.Abstractions;

/// <summary>
/// Marks an entity as soft-deletable instead of physically removed.
/// </summary>
public interface ISoftDeletable
{
    /// <summary>True when the entity is logically deleted.</summary>
    bool IsDeleted { get; set; }

    /// <summary>UTC deletion timestamp.</summary>
    DateTimeOffset? DeletedAt { get; set; }
}
