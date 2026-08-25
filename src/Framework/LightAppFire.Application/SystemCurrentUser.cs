using LightAppFire.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LightAppFire.Application;

/// <summary>
/// Default anonymous user provider for unaudited environments.
/// </summary>
internal sealed class SystemCurrentUser : ICurrentUser
{
    /// <inheritdoc />
    public string? UserId => null;
}
