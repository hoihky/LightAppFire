using LightAppFire.Abstractions;
using LightAppFire.Modules.Catalog.Application.Abstractions;
using LightAppFire.Modules.Catalog.Application.Dtos;
using LightAppFire.Modules.Catalog.Application.Mappings;
using LightAppFire.Modules.Catalog.Application.Queries;
using LightMapper.Generated;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Handlers;

/// <summary>
/// Handles <see cref="GetProductByIdQuery"/>.
/// </summary>
public sealed class GetProductByIdHandler(IProductRepository products)
    : IRequestHandler<GetProductByIdQuery, Result<ProductDto>>
{
    /// <inheritdoc />
    public async Task<Result<ProductDto>> HandleAsync(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (product is null)
        {
            return Result<ProductDto>.Failure(
                AppError.NotFound($"Product '{request.Id}' was not found.", "catalog.product.not_found"));
        }

        var dto = Maps.Map<ProductReadModel, ProductDto>(product.ToReadModel());
        return Result<ProductDto>.Success(dto);
    }
}
