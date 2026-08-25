using LightAppFire.Abstractions;
using LightAppFire.Modules.Catalog.Application.Abstractions;
using LightAppFire.Modules.Catalog.Application.Commands;
using LightAppFire.Modules.Catalog.Application.Dtos;
using LightAppFire.Modules.Catalog.Application.Mappings;
using LightMapper.Generated;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Handlers;

/// <summary>
/// Handles <see cref="UpdateProductCommand"/>.
/// </summary>
public sealed class UpdateProductHandler(
    IProductRepository products,
    ISystemClock clock)
    : IRequestHandler<UpdateProductCommand, Result<ProductDto>>
{
    /// <inheritdoc />
    public async Task<Result<ProductDto>> HandleAsync(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (product is null)
        {
            return Result<ProductDto>.Failure(
                AppError.NotFound($"Product '{request.Id}' was not found.", "catalog.product.not_found"));
        }

        product.Update(request.Name, request.Price, clock.UtcNow);
        await products.UpdateAsync(product, cancellationToken).ConfigureAwait(false);

        var dto = Maps.Map<ProductReadModel, ProductDto>(product.ToReadModel());
        return Result<ProductDto>.Success(dto);
    }
}
