using LightAppFire.Abstractions.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace LightAppFire.Hosting.Api;

/// <summary>
/// Minimal API helpers for versioned module endpoints.
/// </summary>
public static class ApiEndpointExtensions
{
    /// <summary>
    /// Creates a versioned route group such as <c>/api/v1/products</c>.
    /// </summary>
    public static RouteGroupBuilder MapVersionedApiGroup(
        this IEndpointRouteBuilder endpoints,
        ApiVersioningOptions versioningOptions,
        string resource,
        string tag)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        ArgumentNullException.ThrowIfNull(versioningOptions);

        var routePrefix = ApiRouteBuilder.BuildResourcePath(versioningOptions, resource);
        return endpoints
            .MapGroup(routePrefix)
            .WithTags($"{tag} v{versioningOptions.DefaultVersion}");
    }
}
