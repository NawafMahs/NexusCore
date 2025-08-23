using FluentValidation;
using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Common.Behaviors;

/// <summary>
/// Pipeline behavior for validating requests using FluentValidation.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationBehavior{TRequest, TResponse}"/> class.
    /// </summary>
    /// <param name="validators">The validators for the request.</param>
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    /// <inheritdoc />
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .Where(r => r.Errors.Any())
            .SelectMany(r => r.Errors)
            .ToList();

        if (failures.Any())
        {
            return CreateValidationResult<TResponse>(failures);
        }

        return await next();
    }

    /// <summary>
    /// Creates a validation result based on the response type.
    /// </summary>
    /// <typeparam name="T">The response type.</typeparam>
    /// <param name="failures">The validation failures.</param>
    /// <returns>The validation result.</returns>
    private static T CreateValidationResult<T>(IEnumerable<FluentValidation.Results.ValidationFailure> failures)
    {
        var errorMessages = failures.Select(f => f.ErrorMessage).ToArray();

        // Handle Result<T> types
        if (typeof(T).IsGenericType)
        {
            var genericType = typeof(T).GetGenericTypeDefinition();

            if (genericType == typeof(Result<>))
            {
                var resultType = typeof(T).GetGenericArguments()[0];
                var failureMethod = typeof(Result)
                    .GetMethod(nameof(Result.Invalid))!
                    .MakeGenericMethod(resultType);

                // Convert validation failures to ValidationError objects
                var validationErrors = failures.Select(f => new ValidationError(
                    f.PropertyName ?? "Unknown",
                    f.ErrorMessage,
                    f.ErrorCode ?? "ValidationError",
                    ValidationSeverity.Error
                )).ToArray();

                return (T)failureMethod.Invoke(null, new object[] { validationErrors })!;
            }
        }

        // Handle Result types (non-generic)
        if (typeof(T) == typeof(Result))
        {
            var validationErrors = failures.Select(f => new ValidationError(
                f.PropertyName ?? "Unknown",
                f.ErrorMessage,
                f.ErrorCode ?? "ValidationError",
                ValidationSeverity.Error
            )).ToArray();

            return (T)(object)Result.Invalid(validationErrors);
        }

        // For non-Result types, we need to handle this case properly
        // Since we're enforcing Result<T> usage, this should rarely happen
        // But we'll provide a fallback that creates a Result<T> with the expected type
        var fallbackResultType = typeof(Result<>).MakeGenericType(typeof(T));
        var fallbackFailureMethod = typeof(Result)
            .GetMethod(nameof(Result.Error))!
            .MakeGenericMethod(typeof(T));

        return (T)fallbackFailureMethod.Invoke(null, new object[] { errorMessages })!;
    }
}
