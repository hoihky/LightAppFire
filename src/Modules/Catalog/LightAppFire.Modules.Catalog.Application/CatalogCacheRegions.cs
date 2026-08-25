namespace LightAppFire.Modules.Catalog.Application;

/// <summary>
/// Cache region names used by catalog queries and commands.
/// </summary>
public static class CatalogCacheRegions
{
    /// <summary>Shared cache region for catalog read models.</summary>
    public const string Products = "catalog:products";
}
