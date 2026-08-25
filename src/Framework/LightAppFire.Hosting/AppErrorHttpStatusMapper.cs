using LightAppFire.Abstractions;

namespace LightAppFire.Hosting;

/// <summary>
/// Maps <see cref="AppError"/> values to HTTP status codes.
/// </summary>
public static class AppErrorHttpStatusMapper
{
    /// <summary>Resolves the HTTP status code for an application error.</summary>
    public static int MapStatusCode(AppError error) =>
        error.Kind switch
        {
            AppErrorKind.Validation => StatusCodes.Status400BadRequest,
            AppErrorKind.NotFound => StatusCodes.Status404NotFound,
            AppErrorKind.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest,
        };
}
