namespace LightAppFire.Abstractions;

/// <summary>
/// Abstraction over system time for testability.
/// </summary>
public interface ISystemClock
{
    /// <summary>Current UTC date and time.</summary>
    DateTimeOffset UtcNow { get; }
}
