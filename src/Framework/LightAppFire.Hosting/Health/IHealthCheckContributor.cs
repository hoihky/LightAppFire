namespace LightAppFire.Hosting.Health;

/// <summary>
/// Optional module hook for registering ASP.NET Core health checks.
/// </summary>
public interface IHealthCheckContributor
{
    /// <summary>Registers module-specific health checks.</summary>
    void ConfigureHealthChecks(IHealthChecksBuilder builder);
}
