using LightAppFire.Abstractions;
using LightAppFire.Hosting;

namespace LightAppFire.Core.Tests;

public sealed class AppErrorHttpStatusMapperTests
{
    [Theory]
    [InlineData(AppErrorKind.Validation, StatusCodes.Status400BadRequest)]
    [InlineData(AppErrorKind.NotFound, StatusCodes.Status404NotFound)]
    [InlineData(AppErrorKind.Conflict, StatusCodes.Status409Conflict)]
    [InlineData(AppErrorKind.Failure, StatusCodes.Status400BadRequest)]
    public void MapStatusCode_returns_expected_status(AppErrorKind kind, int expectedStatus)
    {
        var error = new AppError("test.error", "Test", kind);
        Assert.Equal(expectedStatus, AppErrorHttpStatusMapper.MapStatusCode(error));
    }
}

public sealed class ProblemDetailsFactoryTests
{
    [Fact]
    public void Create_includes_validation_errors_grouped_by_property()
    {
        var error = AppError.Validation(
            "Validation failed.",
            [
                new ValidationError("Name", "Name is required."),
                new ValidationError("Name", "Name is too short."),
                new ValidationError("Price", "Price must be positive."),
            ]);

        var problem = ProblemDetailsFactory.Create(error);

        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.True(problem.Extensions.ContainsKey("errors"));

        var errors = Assert.IsType<Dictionary<string, string[]>>(problem.Extensions["errors"]);
        Assert.Equal(2, errors.Count);
        Assert.Equal(2, errors["Name"].Length);
        Assert.Single(errors["Price"]);
    }
}
