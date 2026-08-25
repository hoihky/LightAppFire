using System.Reflection;
using LightAppFire.Abstractions;

namespace LightAppFire.Application;

/// <summary>
/// Creates failed <see cref="Result"/> responses for middleware without invoking handlers.
/// </summary>
internal static class ResultResponseFactory
{
    private static readonly MethodInfo CreateGenericFailureMethod =
        typeof(ResultResponseFactory).GetMethod(nameof(CreateGenericFailure), BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new InvalidOperationException("CreateGenericFailure metadata is missing.");

    internal static bool TryCreateFailure<TResponse>(AppError error, out TResponse response)
    {
        var responseType = typeof(TResponse);

        if (responseType == typeof(Result))
        {
            response = (TResponse)(object)Result.Failure(error);
            return true;
        }

        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var valueType = responseType.GetGenericArguments()[0];
            var closed = CreateGenericFailureMethod.MakeGenericMethod(valueType);
            response = (TResponse)closed.Invoke(null, [error])!;
            return true;
        }

        response = default!;
        return false;
    }

    private static Result<T> CreateGenericFailure<T>(AppError error) => Result<T>.Failure(error);
}
