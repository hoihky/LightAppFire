using LightAppFire.Abstractions;

namespace LightAppFire.Application;

/// <summary>
/// Default scoped implementation of <see cref="IRequestContext"/>.
/// </summary>
internal sealed class RequestContext : IRequestContext
{
    /// <inheritdoc />
    public string CorrelationId { get; private set; } = string.Empty;

    /// <inheritdoc />
    public void SetCorrelationId(string correlationId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(correlationId);
        CorrelationId = correlationId;
    }
}
