using LightAppFire.Abstractions;
using LightAppFire.Core;

namespace LightAppFire.Core.Tests;

public sealed class ResultTests
{
    [Fact]
    public void Success_without_payload_is_successful()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
    }

    [Fact]
    public void Failure_without_payload_carries_error()
    {
        var error = AppError.Validation("Invalid input.");
        var result = Result.Failure(error);

        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void Success_with_payload_returns_value()
    {
        var result = Result<int>.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Failure_with_payload_does_not_expose_value()
    {
        var result = Result<string>.Failure("test.error", "Something failed.");

        Assert.True(result.IsFailure);
        Assert.Equal("test.error", result.Error.Code);
        Assert.Equal("Something failed.", result.Error.Message);
    }

    [Fact]
    public void Implicit_conversion_wraps_value_in_success()
    {
        Result<string> result = "hello";

        Assert.True(result.IsSuccess);
        Assert.Equal("hello", result.Value);
    }
}

public sealed class GuardTests
{
    [Fact]
    public void AgainstNullOrWhiteSpace_throws_for_blank_values()
    {
        Assert.Throws<ArgumentException>(() => Guard.AgainstNullOrWhiteSpace("  ", "name"));
    }

    [Fact]
    public void AgainstNegative_throws_for_negative_decimal()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegative(-1m, "price"));
    }

    [Fact]
    public void AgainstNegative_allows_zero()
    {
        var price = Guard.AgainstNegative(0m, "price");
        Assert.Equal(0m, price);
    }
}

public sealed class ValueObjectTests
{
    private sealed class Money(decimal amount, string currency) : ValueObject
    {
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return amount;
            yield return currency;
        }
    }

    [Fact]
    public void Value_objects_with_same_components_are_equal()
    {
        var left = new Money(10m, "USD");
        var right = new Money(10m, "USD");

        Assert.Equal(left, right);
        Assert.True(left == right);
    }

    [Fact]
    public void Value_objects_with_different_components_are_not_equal()
    {
        var left = new Money(10m, "USD");
        var right = new Money(10m, "EUR");

        Assert.NotEqual(left, right);
    }
}
