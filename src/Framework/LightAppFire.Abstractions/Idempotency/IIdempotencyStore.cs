namespace LightAppFire.Abstractions.Idempotency;

/// <summary>
/// Persists idempotent HTTP responses keyed by client-supplied idempotency tokens.
/// </summary>
public interface IIdempotencyStore
{
    /// <summary>Attempts to retrieve a previously stored response.</summary>
    Task<IdempotencyRecord?> GetAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Stores a completed idempotent response.</summary>
    Task StoreAsync(
        string key,
        IdempotencyRecord record,
        TimeSpan retention,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Snapshot of an HTTP response stored for idempotent replay.
/// </summary>
/// <param name="StatusCode">HTTP status code.</param>
/// <param name="ContentType">Response content type.</param>
/// <param name="Body">Serialized response body.</param>
public sealed record IdempotencyRecord(int StatusCode, string? ContentType, byte[] Body);
