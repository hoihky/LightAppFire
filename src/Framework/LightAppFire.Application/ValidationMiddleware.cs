using FluentValidation;
using LightAppFire.Abstractions;
using LightMediator;
using Microsoft.Extensions.Logging;

namespace LightAppFire.Application;

/// <summary>
/// Validates mediator requests using registered FluentValidation validators before the handler runs.
/// </summary>
public sealed class ValidationMiddleware<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators,
    ILogger<ValidationMiddleware<TRequest, TResponse>> logger)
    : IRequestMiddleware<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> InvokeAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validatorList = validators as IReadOnlyList<IValidator<TRequest>> ?? validators.ToArray();
        if (validatorList.Count == 0)
            return await next(cancellationToken).ConfigureAwait(false);

        var context = new ValidationContext<TRequest>(request);
        var failures = new List<FluentValidation.Results.ValidationFailure>();

        foreach (var validator in validatorList)
        {
            var result = await validator.ValidateAsync(context, cancellationToken).ConfigureAwait(false);
            if (!result.IsValid)
                failures.AddRange(result.Errors);
        }

        if (failures.Count == 0)
            return await next(cancellationToken).ConfigureAwait(false);

        var errors = failures
            .Select(failure => new ValidationError(failure.PropertyName, failure.ErrorMessage))
            .ToList();

        logger.LogInformation(
            "Validation failed for {RequestType} with {ErrorCount} error(s)",
            typeof(TRequest).Name,
            errors.Count);

        var appError = AppError.Validation(
            "One or more validation errors occurred.",
            errors);

        if (ResultResponseFactory.TryCreateFailure(appError, out TResponse failureResponse))
            return failureResponse;

        throw new RequestValidationException(errors);
    }
}
