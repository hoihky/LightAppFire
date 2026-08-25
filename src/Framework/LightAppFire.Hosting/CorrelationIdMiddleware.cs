using LightAppFire.Abstractions;

namespace LightAppFire.Hosting;

/// <summary>
/// Ensures every HTTP request has a correlation identifier for logging and tracing.
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    /// <summary>Request and response header name for the correlation identifier.</summary>
    public const string HeaderName = "X-Correlation-Id";

    /// <inheritdoc />
    public async Task InvokeAsync(HttpContext context, IRequestContext requestContext)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(requestContext);

        var correlationId = ResolveCorrelationId(context);
        requestContext.SetCorrelationId(correlationId);
        context.Response.Headers[HeaderName] = correlationId;

        await next(context).ConfigureAwait(false);
    }

    private static string ResolveCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(HeaderName, out var headerValues)
            && !string.IsNullOrWhiteSpace(headerValues.ToString()))
        {
            return headerValues.ToString();
        }

        return Guid.NewGuid().ToString("N");
    }
}
