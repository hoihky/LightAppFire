namespace LightAppFire.Modules.Catalog.Application.Dtos;

/// <summary>
/// Product data returned from catalog use cases.
/// </summary>
public sealed partial class ProductDto
{
    /// <summary>Product identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Display name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Unit price.</summary>
    public decimal Price { get; set; }
}
