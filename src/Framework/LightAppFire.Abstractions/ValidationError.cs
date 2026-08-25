namespace LightAppFire.Abstractions;

/// <summary>
/// A single field-level validation failure.
/// </summary>
/// <param name="PropertyName">Validated property or field name.</param>
/// <param name="Message">Validation message.</param>
public sealed record ValidationError(string PropertyName, string Message);
