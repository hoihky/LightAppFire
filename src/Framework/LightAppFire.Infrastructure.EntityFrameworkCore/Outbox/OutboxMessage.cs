namespace LightAppFire.Infrastructure.EntityFrameworkCore.Outbox;

/// <summary>
/// Persisted outbox message for reliable downstream dispatch.
/// </summary>
public sealed class OutboxMessage
{
    /// <summary>Message identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Full CLR type name of the original event.</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Serialized event payload.</summary>
    public string Payload { get; set; } = string.Empty;

    /// <summary>UTC timestamp when the message was stored.</summary>
    public DateTimeOffset OccurredOn { get; set; }

    /// <summary>UTC timestamp when the message was processed, if completed.</summary>
    public DateTimeOffset? ProcessedOn { get; set; }
}
