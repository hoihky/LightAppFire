namespace LightAppFire.Abstractions;

/// <summary>
/// Classifies application errors for HTTP status mapping and logging.
/// </summary>
public enum AppErrorKind
{
    /// <summary>Unexpected or generic business failure.</summary>
    Failure = 0,

    /// <summary>Input validation failure.</summary>
    Validation = 1,

    /// <summary>Requested resource was not found.</summary>
    NotFound = 2,

    /// <summary>Resource state conflict.</summary>
    Conflict = 3,
}
