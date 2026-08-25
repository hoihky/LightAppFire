namespace LightAppFire.Abstractions.Configuration;

/// <summary>
/// Root configuration section for LightAppFire platform features.
/// </summary>
public sealed class LightAppFireOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "LightAppFire";

    /// <summary>API versioning settings.</summary>
    public ApiVersioningOptions ApiVersioning { get; set; } = new();

    /// <summary>CORS settings.</summary>
    public CorsOptions Cors { get; set; } = new();

    /// <summary>Rate limiting settings.</summary>
    public RateLimitingOptions RateLimiting { get; set; } = new();

    /// <summary>Query caching settings.</summary>
    public QueryCachingOptions QueryCaching { get; set; } = new();

    /// <summary>HTTP idempotency settings.</summary>
    public IdempotencyOptions Idempotency { get; set; } = new();
}
