namespace LightAppFire.Abstractions;

/// <summary>
/// Thrown when request validation fails outside of a <see cref="Result"/> response type.
/// </summary>
public sealed class RequestValidationException : Exception
{
    /// <summary>Creates an exception from validation failures.</summary>
    public RequestValidationException(IReadOnlyList<ValidationError> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
    }

    /// <summary>Field-level validation failures.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }
}
