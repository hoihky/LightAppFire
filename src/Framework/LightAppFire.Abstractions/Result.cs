namespace LightAppFire.Abstractions;

/// <summary>
/// Represents the outcome of an operation without a return value.
/// </summary>
public readonly struct Result
{
    private Result(bool isSuccess, AppError error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>True when the operation completed successfully.</summary>
    public bool IsSuccess { get; }

    /// <summary>True when the operation failed.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>Error details when <see cref="IsFailure"/> is true.</summary>
    public AppError Error { get; }

    /// <summary>Creates a successful result.</summary>
    public static Result Success() => new(true, default!);

    /// <summary>Creates a failed result.</summary>
    public static Result Failure(AppError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new(false, error);
    }

    /// <summary>Creates a failed result from code and message.</summary>
    public static Result Failure(string code, string message) =>
        Failure(new AppError(code, message));
}

/// <summary>
/// Represents the outcome of an operation that returns a value.
/// </summary>
/// <typeparam name="T">Success payload type.</typeparam>
public readonly struct Result<T>
{
    private Result(bool isSuccess, T value, AppError error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    /// <summary>True when the operation completed successfully.</summary>
    public bool IsSuccess { get; }

    /// <summary>True when the operation failed.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>Success payload when <see cref="IsSuccess"/> is true.</summary>
    public T Value { get; }

    /// <summary>Error details when <see cref="IsFailure"/> is true.</summary>
    public AppError Error { get; }

    /// <summary>Creates a successful result with a value.</summary>
    public static Result<T> Success(T value) => new(true, value, default!);

    /// <summary>Creates a failed result.</summary>
    public static Result<T> Failure(AppError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new(false, default!, error);
    }

    /// <summary>Creates a failed result from code and message.</summary>
    public static Result<T> Failure(string code, string message) =>
        Failure(new AppError(code, message));

    /// <summary>Implicitly converts a value to a successful result.</summary>
    public static implicit operator Result<T>(T value) => Success(value);
}
