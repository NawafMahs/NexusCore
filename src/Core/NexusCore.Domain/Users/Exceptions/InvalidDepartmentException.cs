using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Exceptions;

/// <summary>
/// Exception thrown when a department name is invalid.
/// </summary>
public sealed class InvalidDepartmentException : DomainException
{
    /// <summary>
    /// The invalid department name that caused the exception.
    /// </summary>
    public string InvalidDepartment { get; }

    /// <summary>
    /// The validation rule that was violated.
    /// </summary>
    public string ValidationRule { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidDepartmentException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="invalidDepartment">The invalid department name.</param>
    /// <param name="validationRule">The validation rule that was violated.</param>
    public InvalidDepartmentException(string message, string invalidDepartment, string validationRule)
        : base(message, "USER_INVALID_DEPARTMENT")
    {
        InvalidDepartment = invalidDepartment ?? throw new ArgumentNullException(nameof(invalidDepartment));
        ValidationRule = validationRule ?? throw new ArgumentNullException(nameof(validationRule));

        WithDetail("InvalidDepartment", invalidDepartment);
        WithDetail("ValidationRule", validationRule);
        WithDetail("Field", "Department");
    }

    /// <summary>
    /// Creates an exception for a department name that is too long.
    /// </summary>
    /// <param name="department">The department name that was too long.</param>
    /// <param name="maxLength">The maximum allowed length.</param>
    /// <returns>A new InvalidDepartmentException.</returns>
    public static InvalidDepartmentException TooLong(string department, int maxLength)
    {
        return new InvalidDepartmentException(
            $"Department name cannot exceed {maxLength} characters.",
            department ?? string.Empty,
            $"Department name cannot exceed {maxLength} characters");
    }
}
