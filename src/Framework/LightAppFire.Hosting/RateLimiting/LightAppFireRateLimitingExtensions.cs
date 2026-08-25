using System.Threading.RateLimiting;
using LightAppFire.Abstractions.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace LightAppFire.Hosting.RateLimiting;

/// <summary>
/// Registers ASP.NET Core rate limiting from LightAppFire configuration.
/// </summary>
internal static class LightAppFireRateLimitingExtensions
{
    /// <summary>Default rate limiting policy name.</summary>
    public const string DefaultPolicyName = LightAppFireRateLimitingPolicy.Default;

    public static IServiceCollection AddLightAppFireRateLimiting(
        this IServiceCollection services,
        IOptions<LightAppFireOptions> options)
    {
        if (!options.Value.RateLimiting.Enabled)
            return services;

        var rateOptions = options.Value.RateLimiting;

        services.AddRateLimiter(limiterOptions =>
        {
            limiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiterOptions.OnRejected = async (context, cancellationToken) =>
            {
                var problem = new ProblemDetails
                {
                    Title = "Too many requests.",
                    Status = StatusCodes.Status429TooManyRequests,
                    Type = "rate_limit.exceeded",
                };

                problem.Extensions["code"] = "rate_limit.exceeded";
                problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsJsonAsync(problem, cancellationToken)
                    .ConfigureAwait(false);
            };

            limiterOptions.AddPolicy(DefaultPolicyName, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = rateOptions.PermitLimit,
                        Window = TimeSpan.FromSeconds(rateOptions.WindowSeconds),
                        QueueLimit = rateOptions.QueueLimit,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    }));
        });

        return services;
    }
}
