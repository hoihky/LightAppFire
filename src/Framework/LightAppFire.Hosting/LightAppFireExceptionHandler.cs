using LightAppFire.Abstractions;
using LightMediator;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;

namespace LightAppFire.Hosting;

/// <summary>
/// Maps unhandled exceptions to RFC 7807 problem details responses.
/// </summary>
public sealed class LightAppFireExceptionHandler(IHostEnvironment environment) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            RequestValidationException validationException => ProblemDetailsFactory.Create(
                AppError.Validation("One or more validation errors occurred.", validationException.Errors)),
            HandlerNotFoundException handlerNotFound => ProblemDetailsFactory.CreateForException(
                handlerNotFound,
                httpContext,
                environment.IsDevelopment()),
            _ => ProblemDetailsFactory.CreateForException(
                exception,
                httpContext,
                environment.IsDevelopment()),
        };

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
