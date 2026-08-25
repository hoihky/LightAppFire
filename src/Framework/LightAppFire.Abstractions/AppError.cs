namespace LightAppFire.Abstractions;

/// <summary>
/// Structured application error suitable for mapping to HTTP problem details.
/// </summary>
/// <param name="Code">Stable machine-readable error code.</param>
/// <param name="Message">Human-readable description.</param>
/// <param name="Kind">Error classification for status mapping.</param>
/// <param name="ValidationErrors">Optional field-level validation failures.</param>
/// <param name="Metadata">Optional additional context.</param>
public sealed record AppError(
    string Code,
    string Message,
    AppErrorKind Kind = AppErrorKind.Failure,
    IReadOnlyList<ValidationError>? ValidationErrors = null,
    IReadOnlyDictionary<string, object?>? Metadata = null)
{
    /// <summary>Creates a validation-style error.</summary>
    public static AppError Validation(string message, string code = "validation.failed") =>
        new(code, message, AppErrorKind.Validation);

    /// <summary>Creates a validation error with field failures.</summary>
    public static AppError Validation(
        string message,
        IReadOnlyList<ValidationError> errors,
        string code = "validation.failed") =>
        new(code, message, AppErrorKind.Validation, errors);

    /// <summary>Creates a not-found error.</summary>
    public static AppError NotFound(string message, string code = "resource.not_found") =>
        new(code, message, AppErrorKind.NotFound);

    /// <summary>Creates a conflict error.</summary>
    public static AppError Conflict(string message, string code = "resource.conflict") =>
        new(code, message, AppErrorKind.Conflict);
}
