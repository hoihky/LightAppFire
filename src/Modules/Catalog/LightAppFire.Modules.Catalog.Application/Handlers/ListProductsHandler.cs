using LightAppFire.Abstractions;
using LightAppFire.Modules.Catalog.Application.Abstractions;
using LightAppFire.Modules.Catalog.Application.Dtos;
using LightAppFire.Modules.Catalog.Application.Mappings;
using LightAppFire.Modules.Catalog.Application.Queries;
using LightMapper.Generated;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Handlers;

/// <summary>
/// Handles <see cref="ListProductsQuery"/>.
/// </summary>
public sealed class ListProductsHandler(IProductRepository products)
    : IRequestHandler<ListProductsQuery, Result<PagedResult<ProductDto>>>
{
    /// <inheritdoc />
    public async Task<Result<PagedResult<ProductDto>>> HandleAsync(
        ListProductsQuery request,
        CancellationToken cancellationToken)
    {
        var pagedRequest = new PagedRequest(request.Page, request.PageSize);
        var (items, totalCount) = await products
            .ListAsync(pagedRequest.Skip, pagedRequest.PageSize, cancellationToken)
            .ConfigureAwait(false);

        var dtos = items
            .Select(product => Maps.Map<ProductReadModel, ProductDto>(product.ToReadModel()))
            .ToList();

        return Result<PagedResult<ProductDto>>.Success(new PagedResult<ProductDto>
        {
            Items = dtos,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
        });
    }
}
