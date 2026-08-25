namespace LightAppFire.Core;

/// <summary>
/// Common argument validation helpers for domain and application code.
/// </summary>
public static class Guard
{
    /// <summary>Throws when <paramref name="value"/> is null.</summary>
    public static T AgainstNull<T>(T? value, string parameterName)
        where T : class
    {
        if (value is null)
            throw new ArgumentNullException(parameterName);

        return value;
    }

    /// <summary>Throws when <paramref name="value"/> is null, empty, or whitespace.</summary>
    public static string AgainstNullOrWhiteSpace(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value cannot be null or whitespace.", parameterName);

        return value;
    }

    /// <summary>Throws when <paramref name="value"/> is negative.</summary>
    public static decimal AgainstNegative(decimal value, string parameterName)
    {
        if (value < 0m)
            throw new ArgumentOutOfRangeException(parameterName, value, "Value cannot be negative.");

        return value;
    }

    /// <summary>Throws when <paramref name="value"/> is zero or negative.</summary>
    public static decimal AgainstZeroOrNegative(decimal value, string parameterName)
    {
        if (value <= 0m)
            throw new ArgumentOutOfRangeException(parameterName, value, "Value must be greater than zero.");

        return value;
    }
}
