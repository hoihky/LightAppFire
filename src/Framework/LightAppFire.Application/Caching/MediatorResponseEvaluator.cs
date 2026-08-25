using LightAppFire.Abstractions;

namespace LightAppFire.Application.Caching;

/// <summary>
/// Evaluates mediator handler responses for cache eligibility.
/// </summary>
public static class MediatorResponseEvaluator
{
    public static bool IsSuccess<TResponse>(TResponse response)
    {
        if (response is null)
            return false;

        return response switch
        {
            Result result => result.IsSuccess,
            Result<object> genericResult => genericResult.IsSuccess,
            _ => IsResultTypeSuccess(response),
        };
    }

    private static bool IsResultTypeSuccess<TResponse>(TResponse response)
    {
        var type = response!.GetType();
        if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(Result<>))
            return true;

        var property = type.GetProperty(nameof(Result<object>.IsSuccess));
        return property is not null && (bool)property.GetValue(response)!;
    }
}
