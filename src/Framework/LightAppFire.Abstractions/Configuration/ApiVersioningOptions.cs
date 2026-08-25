namespace LightAppFire.Abstractions.Configuration;

/// <summary>
/// URL-segment API versioning settings.
/// </summary>
public sealed class ApiVersioningOptions
{
    /// <summary>Default API version exposed in route prefixes (e.g. <c>1</c> → <c>/api/v1</c>).</summary>
    public string DefaultVersion { get; set; } = "1";
}
