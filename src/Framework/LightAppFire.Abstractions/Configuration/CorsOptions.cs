namespace LightAppFire.Abstractions.Configuration;

/// <summary>
/// Cross-origin resource sharing settings.
/// </summary>
public sealed class CorsOptions
{
    /// <summary>When false, CORS middleware is not registered.</summary>
    public bool Enabled { get; set; }

    /// <summary>Allowed browser origins.</summary>
    public string[] AllowedOrigins { get; set; } = [];
}
