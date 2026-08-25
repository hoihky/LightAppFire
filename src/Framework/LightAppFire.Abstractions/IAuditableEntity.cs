namespace LightAppFire.Abstractions;

/// <summary>
/// Tracks creation and modification metadata for persisted entities.
/// </summary>
public interface IAuditableEntity
{
    /// <summary>UTC creation timestamp.</summary>
    DateTimeOffset CreatedAt { get; set; }

    /// <summary>Creator identifier.</summary>
    string CreatedBy { get; set; }

    /// <summary>UTC last modification timestamp.</summary>
    DateTimeOffset? ModifiedAt { get; set; }

    /// <summary>Last modifier identifier.</summary>
    string? ModifiedBy { get; set; }
}
