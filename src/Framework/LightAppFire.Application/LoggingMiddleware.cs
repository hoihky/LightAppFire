using LightAppFire.Abstractions;
using LightMediator;
using Microsoft.Extensions.Logging;

namespace LightAppFire.Application;

/// <summary>
/// Logs elapsed time for each mediator request handled by the pipeline.
/// </summary>
public sealed class LoggingMiddleware<TRequest, TResponse>(
    ILogger<LoggingMiddleware<TRequest, TResponse>> logger,
    IRequestContext requestContext)
    : IRequestMiddleware<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> InvokeAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var correlationId = requestContext.CorrelationId;

        logger.LogDebug(
            "Handling {RequestName} [CorrelationId={CorrelationId}]",
            requestName,
            correlationId);

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            return await next(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            stopwatch.Stop();
            logger.LogInformation(
                "Handled {RequestName} in {ElapsedMilliseconds}ms [CorrelationId={CorrelationId}]",
                requestName,
                stopwatch.ElapsedMilliseconds,
                correlationId);
        }
    }
}
