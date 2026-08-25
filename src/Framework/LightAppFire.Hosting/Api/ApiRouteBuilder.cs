using LightAppFire.Abstractions.Configuration;

namespace LightAppFire.Hosting.Api;

/// <summary>
/// Builds versioned API route prefixes.
/// </summary>
public static class ApiRouteBuilder
{
    /// <summary>Builds a versioned API resource path.</summary>
    public static string BuildResourcePath(ApiVersioningOptions options, string resource, Guid? id = null)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(resource))
            throw new ArgumentException("Resource must not be empty.", nameof(resource));

        var basePath = $"/api/v{options.DefaultVersion}/{resource.Trim('/')}";
        return id is null ? basePath : $"{basePath}/{id}";
    }
}
