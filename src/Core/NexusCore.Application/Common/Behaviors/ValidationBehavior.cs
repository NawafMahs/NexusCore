using FluentValidation;
using MediatR;
using NexusCore.Core.Common;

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
        var errorMessages = failures.Select(f => f.ErrorMessage).ToList();
        var errorMessage = string.Join("; ", errorMessages);

        if (typeof(T).IsGenericType)
        {
            var genericType = typeof(T).GetGenericTypeDefinition();

            if (genericType == typeof(Result<>))
            {
                var resultType = typeof(T).GetGenericArguments()[0];
                var failureMethod = typeof(Result)
                    .GetMethod(nameof(Result.Failure))!
                    .MakeGenericMethod(resultType);

                var error = Error.Validation(errorMessage);
                return (T)failureMethod.Invoke(null, new object[] { error })!;
            }
        }

        if (typeof(T) == typeof(Result))
        {
            var error = Error.Validation(errorMessage);
            return (T)(object)Result.Failure(error);
        }

        throw new ValidationException(failures);
    }
}
