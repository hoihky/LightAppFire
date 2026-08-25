namespace LightAppFire.Abstractions;

/// <summary>
/// Per-request ambient context populated by HTTP middleware.
/// </summary>
public interface IRequestContext
{
    /// <summary>Correlation identifier for the current request.</summary>
    string CorrelationId { get; }

    /// <summary>Sets the correlation identifier for the current scope.</summary>
    void SetCorrelationId(string correlationId);
}
