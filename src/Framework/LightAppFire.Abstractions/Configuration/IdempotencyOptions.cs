namespace LightAppFire.Abstractions.Configuration;

/// <summary>
/// HTTP idempotency middleware settings for mutating requests.
/// </summary>
public sealed class IdempotencyOptions
{
    /// <summary>When false, idempotency middleware is not registered.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>HTTP header carrying the idempotency key.</summary>
    public string HeaderName { get; set; } = "Idempotency-Key";

    /// <summary>How long completed idempotent responses are retained.</summary>
    public int RetentionSeconds { get; set; } = 86400;
}
