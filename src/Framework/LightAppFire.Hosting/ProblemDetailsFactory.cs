using LightAppFire.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace LightAppFire.Hosting;

/// <summary>
/// Builds RFC 7807 problem details from application errors.
/// </summary>
public static class ProblemDetailsFactory
{
    /// <summary>Creates problem details for an application error.</summary>
    public static ProblemDetails Create(AppError error, HttpContext? httpContext = null)
    {
        var problem = new ProblemDetails
        {
            Title = error.Message,
            Status = AppErrorHttpStatusMapper.MapStatusCode(error),
            Type = error.Code,
        };

        problem.Extensions["code"] = error.Code;

        if (httpContext is not null)
            problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (error.ValidationErrors is { Count: > 0 })
        {
            problem.Extensions["errors"] = error.ValidationErrors
                .GroupBy(item => item.PropertyName, StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(item => item.Message).ToArray(),
                    StringComparer.Ordinal);
        }

        if (error.Metadata is not null)
        {
            foreach (var (key, value) in error.Metadata)
                problem.Extensions[key] = value;
        }

        return problem;
    }

    /// <summary>Creates problem details for an unhandled exception.</summary>
    public static ProblemDetails CreateForException(
        Exception exception,
        HttpContext httpContext,
        bool includeExceptionDetails)
    {
        var problem = new ProblemDetails
        {
            Title = includeExceptionDetails ? exception.Message : "An unexpected error occurred.",
            Status = StatusCodes.Status500InternalServerError,
            Type = "server.error",
        };

        problem.Extensions["code"] = "server.error";
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (includeExceptionDetails)
            problem.Extensions["detail"] = exception.ToString();

        return problem;
    }
}
