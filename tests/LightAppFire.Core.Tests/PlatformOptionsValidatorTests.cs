using LightAppFire.Abstractions.Configuration;
using LightAppFire.Hosting.Api;
using LightAppFire.Hosting.Configuration;
using Microsoft.Extensions.Options;

namespace LightAppFire.Core.Tests;

public sealed class LightAppFireOptionsValidatorTests
{
    private readonly LightAppFireOptionsValidator _validator = new();

    [Fact]
    public void Validate_succeeds_for_default_options()
    {
        var result = _validator.Validate(null, new LightAppFireOptions());
        Assert.False(result.Failed);
    }

    [Fact]
    public void Validate_fails_when_api_version_is_missing()
    {
        var options = new LightAppFireOptions
        {
            ApiVersioning = new ApiVersioningOptions { DefaultVersion = "  " },
        };

        var result = _validator.Validate(null, options);
        Assert.True(result.Failed);
    }

    [Fact]
    public void Validate_fails_when_cors_enabled_without_origins()
    {
        var options = new LightAppFireOptions
        {
            Cors = new CorsOptions { Enabled = true, AllowedOrigins = [] },
        };

        var result = _validator.Validate(null, options);
        Assert.True(result.Failed);
    }
}

public sealed class ApiRouteBuilderTests
{
    [Fact]
    public void BuildResourcePath_includes_version_and_optional_identifier()
    {
        var options = new ApiVersioningOptions { DefaultVersion = "1" };

        Assert.Equal("/api/v1/products", ApiRouteBuilder.BuildResourcePath(options, "products"));
        Assert.Equal(
            "/api/v1/products/3fa85f64-5717-4562-b3fc-2c963f66afa6",
            ApiRouteBuilder.BuildResourcePath(options, "products", Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6")));
    }
}
