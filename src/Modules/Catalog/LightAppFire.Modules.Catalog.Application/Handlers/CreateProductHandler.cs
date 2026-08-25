using LightAppFire.Abstractions;
using LightAppFire.Modules.Catalog.Application.Abstractions;
using LightAppFire.Modules.Catalog.Application.Commands;
using LightAppFire.Modules.Catalog.Application.Dtos;
using LightAppFire.Modules.Catalog.Application.Mappings;
using LightAppFire.Modules.Catalog.Domain.Entities;
using LightMapper.Generated;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Handlers;

/// <summary>
/// Handles <see cref="CreateProductCommand"/>.
/// </summary>
public sealed class CreateProductHandler(
    IProductRepository products,
    ISystemClock clock)
    : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    /// <inheritdoc />
    public async Task<Result<ProductDto>> HandleAsync(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = Product.Create(request.Name, request.Price, clock.UtcNow);
        await products.AddAsync(product, cancellationToken).ConfigureAwait(false);

        var dto = Maps.Map<ProductReadModel, ProductDto>(product.ToReadModel());
        return Result<ProductDto>.Success(dto);
    }
}
