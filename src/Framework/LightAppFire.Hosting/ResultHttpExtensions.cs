using LightAppFire.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace LightAppFire.Hosting;

/// <summary>
/// Maps <see cref="Result{T}"/> values to minimal API HTTP results.
/// </summary>
public static class ResultHttpExtensions
{
    /// <summary>
    /// Converts a result to an HTTP result using problem details for failures.
    /// </summary>
    public static IResult ToHttpResult<T>(this Result<T> result, HttpContext? httpContext = null)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        return CreateProblemResult(result.Error, httpContext);
    }

    /// <summary>
    /// Converts a result without payload to 204 No Content or a problem response.
    /// </summary>
    public static IResult ToHttpResult(this Result result, HttpContext? httpContext = null)
    {
        if (result.IsSuccess)
            return Results.NoContent();

        return CreateProblemResult(result.Error, httpContext);
    }

    private static IResult CreateProblemResult(AppError error, HttpContext? httpContext)
    {
        var problem = ProblemDetailsFactory.Create(error, httpContext);
        return Results.Problem(problem);
    }
}
