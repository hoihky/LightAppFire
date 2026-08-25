using LightAppFire.Core.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LightAppFire.Infrastructure.EntityFrameworkCore.Outbox;

/// <summary>
/// Background stub that will dispatch pending outbox messages in a future release.
/// </summary>
public sealed class OutboxDispatcherHostedService(
    ILogger<OutboxDispatcherHostedService> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Outbox dispatcher started (stub — no external dispatch yet).");

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken).ConfigureAwait(false);
        }
    }
}
