namespace LightAppFire.Abstractions.Configuration;

/// <summary>
/// Global fixed-window rate limiting settings.
/// </summary>
public sealed class RateLimitingOptions
{
    /// <summary>When false, rate limiting middleware is not registered.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Maximum requests allowed per partition within the window.</summary>
    public int PermitLimit { get; set; } = 100;

    /// <summary>Window length in seconds.</summary>
    public int WindowSeconds { get; set; } = 60;

    /// <summary>Maximum queued requests when limit is reached.</summary>
    public int QueueLimit { get; set; }
}
