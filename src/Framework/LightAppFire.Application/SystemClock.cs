using LightAppFire.Abstractions;

namespace LightAppFire.Application;

/// <summary>
/// System clock backed by <see cref="DateTimeOffset.UtcNow"/>.
/// </summary>
internal sealed class SystemClock : ISystemClock
{
    /// <inheritdoc />
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
