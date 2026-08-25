using LightAppFire.Application.DomainEvents;
using LightAppFire.Core.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace LightAppFire.Core.Tests;

public sealed class DomainEventDispatcherTests
{
    private sealed record SampleEvent(DateTimeOffset OccurredOn) : IDomainEvent;

    private sealed class FirstHandler : IDomainEventHandler<SampleEvent>
    {
        public int Count { get; private set; }

        public Task HandleAsync(SampleEvent domainEvent, CancellationToken cancellationToken)
        {
            Count++;
            return Task.CompletedTask;
        }
    }

    private sealed class SecondHandler : IDomainEventHandler<SampleEvent>
    {
        public int Count { get; private set; }

        public Task HandleAsync(SampleEvent domainEvent, CancellationToken cancellationToken)
        {
            Count++;
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task DispatchAsync_invokes_all_registered_handlers_for_event_type()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IDomainEventHandler<SampleEvent>, FirstHandler>()
            .AddSingleton<IDomainEventHandler<SampleEvent>, SecondHandler>()
            .AddDomainEventDispatching()
            .BuildServiceProvider();

        var dispatcher = services.GetRequiredService<IDomainEventDispatcher>();
        var sampleEvent = new SampleEvent(DateTimeOffset.UtcNow);

        var first = services.GetServices<IDomainEventHandler<SampleEvent>>().OfType<FirstHandler>().Single();
        var second = services.GetServices<IDomainEventHandler<SampleEvent>>().OfType<SecondHandler>().Single();

        await dispatcher.DispatchAsync([sampleEvent]);

        Assert.Equal(1, first.Count);
        Assert.Equal(1, second.Count);
    }
}
