using LightAppFire.Abstractions.Configuration;
using Microsoft.Extensions.Options;

namespace LightAppFire.Hosting.Configuration;

/// <summary>
/// Validates <see cref="LightAppFireOptions"/> at startup.
/// </summary>
public sealed class LightAppFireOptionsValidator : IValidateOptions<LightAppFireOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, LightAppFireOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ApiVersioning.DefaultVersion))
            return ValidateOptionsResult.Fail("LightAppFire:ApiVersioning:DefaultVersion must not be empty.");

        if (options.RateLimiting.Enabled)
        {
            if (options.RateLimiting.PermitLimit <= 0)
                return ValidateOptionsResult.Fail("LightAppFire:RateLimiting:PermitLimit must be greater than zero.");

            if (options.RateLimiting.WindowSeconds <= 0)
                return ValidateOptionsResult.Fail("LightAppFire:RateLimiting:WindowSeconds must be greater than zero.");
        }

        if (options.QueryCaching.DefaultDurationSeconds <= 0)
            return ValidateOptionsResult.Fail("LightAppFire:QueryCaching:DefaultDurationSeconds must be greater than zero.");

        if (options.Idempotency.RetentionSeconds <= 0)
            return ValidateOptionsResult.Fail("LightAppFire:Idempotency:RetentionSeconds must be greater than zero.");

        if (options.Cors.Enabled && options.Cors.AllowedOrigins.Length == 0)
            return ValidateOptionsResult.Fail("LightAppFire:Cors:AllowedOrigins must contain at least one origin when CORS is enabled.");

        return ValidateOptionsResult.Success;
    }
}
