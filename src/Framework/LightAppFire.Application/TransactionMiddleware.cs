using LightAppFire.Abstractions;
using LightMediator;
using Microsoft.Extensions.Logging;

namespace LightAppFire.Application;

/// <summary>
/// Wraps transactional requests in a unit-of-work transaction boundary.
/// </summary>
public sealed class TransactionMiddleware<TRequest, TResponse>(
    IUnitOfWork unitOfWork,
    ILogger<TransactionMiddleware<TRequest, TResponse>> logger)
    : IRequestMiddleware<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> InvokeAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ITransactionalRequest)
            return await next(cancellationToken).ConfigureAwait(false);

        await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var response = await next(cancellationToken).ConfigureAwait(false);
            await unitOfWork.CommitTransactionAsync(cancellationToken).ConfigureAwait(false);
            return response;
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "Rolling back transaction for {RequestType}",
                typeof(TRequest).Name);

            await unitOfWork.RollbackTransactionAsync(cancellationToken).ConfigureAwait(false);
            throw;
        }
    }
}
