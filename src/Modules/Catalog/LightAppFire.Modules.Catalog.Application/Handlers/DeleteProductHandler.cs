using LightAppFire.Abstractions;
using LightAppFire.Modules.Catalog.Application.Abstractions;
using LightAppFire.Modules.Catalog.Application.Commands;
using LightMediator;

namespace LightAppFire.Modules.Catalog.Application.Handlers;

/// <summary>
/// Handles <see cref="DeleteProductCommand"/>.
/// </summary>
public sealed class DeleteProductHandler(
    IProductRepository products,
    ISystemClock clock)
    : IRequestHandler<DeleteProductCommand, Result>
{
    /// <inheritdoc />
    public async Task<Result> HandleAsync(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        var deleted = await products.DeleteAsync(request.Id, clock.UtcNow, cancellationToken)
            .ConfigureAwait(false);

        if (!deleted)
        {
            return Result.Failure(
                AppError.NotFound($"Product '{request.Id}' was not found.", "catalog.product.not_found"));
        }

        return Result.Success();
    }
}
