using LightAppFire.Modules.Catalog.Application.Dtos;
using LightMapper;

namespace LightAppFire.Modules.Catalog.Application.Mappings;

/// <summary>
/// Application-layer projection used for compile-time mapping to <see cref="ProductDto"/>.
/// </summary>
[LightMap(typeof(ProductDto))]
public sealed partial class ProductReadModel
{
    /// <summary>Product identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Display name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Unit price.</summary>
    public decimal Price { get; set; }
}
