namespace LightAppFire.Abstractions;

/// <summary>
/// Provides the current authenticated user identifier when available.
/// </summary>
public interface ICurrentUser
{
    /// <summary>Current user identifier, or null when anonymous.</summary>
    string? UserId { get; }
}
