using FluentValidation;
using FluentValidation.Results;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Extensions;


/// <summary>
/// Provides extension methods to convert <see cref="ValidationResult"/> from FluentValidation
/// into a list of custom <see cref="ValidationError"/> objects with mapped severity.
/// </summary>
public static class FluentValidationResultExtensions
{
    /// <summary>
    /// Converts a <see cref="ValidationResult"/> into a list of <see cref="ValidationError"/>.
    /// </summary>
    /// <param name="validationResult">The validation result to convert.</param>
    /// <returns>A list of <see cref="ValidationError"/> representing each validation failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="validationResult"/> is null.</exception>
    public static List<ValidationError> AsErrors(this ValidationResult validationResult)
    {
        if (validationResult is null)
            throw new ArgumentNullException(nameof(validationResult));

        return validationResult.Errors?
            .Select(error => new ValidationError
            {
                Severity = MapSeverity(error.Severity),
                ErrorMessage = error.ErrorMessage,
                ErrorCode = error.ErrorCode,
                Identifier = error.PropertyName
            })
            .ToList() ?? new();
    }

    /// <summary>
    /// Maps FluentValidation <see cref="Severity"/> to custom <see cref="ValidationSeverity"/>.
    /// </summary>
    /// <param name="severity">The FluentValidation severity value.</param>
    /// <returns>The corresponding <see cref="ValidationSeverity"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the severity value is not recognized.</exception>
    public static ValidationSeverity MapSeverity(Severity severity)
    {
        return severity switch
        {
            Severity.Error => ValidationSeverity.Error,
            Severity.Warning => ValidationSeverity.Warning,
            Severity.Info => ValidationSeverity.Info,
            _ => throw new ArgumentOutOfRangeException(nameof(severity), severity, "Unexpected severity value"),
        };
    }
}

