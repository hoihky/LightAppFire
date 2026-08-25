namespace LightAppFire.Abstractions.Caching;

/// <summary>
/// Provides a logical cache region name used for grouped invalidation.
/// </summary>
public interface ICacheRegionProvider
{
    /// <summary>Cache region identifier (e.g. module name).</summary>
    string CacheRegion { get; }
}
