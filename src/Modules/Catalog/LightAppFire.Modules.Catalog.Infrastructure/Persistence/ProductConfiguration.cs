using LightAppFire.Modules.Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LightAppFire.Modules.Catalog.Infrastructure.Persistence;

/// <summary>
/// EF Core mapping for <see cref="Product"/>.
/// </summary>
public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);
        builder.Property(product => product.Name).HasMaxLength(200).IsRequired();
        builder.Property(product => product.Price).HasPrecision(18, 2);
        builder.Property(product => product.CreatedBy).HasMaxLength(128).IsRequired();
        builder.Property(product => product.ModifiedBy).HasMaxLength(128);
        builder.HasIndex(product => product.Name);
    }
}
