using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Exceptions;

/// <summary>
/// Exception thrown when an employee ID is invalid.
/// </summary>
public sealed class InvalidEmployeeIdException : DomainException
{
    /// <summary>
    /// The invalid employee ID that caused the exception.
    /// </summary>
    public string InvalidEmployeeId { get; }

    /// <summary>
    /// The validation rule that was violated.
    /// </summary>
    public string ValidationRule { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidEmployeeIdException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="invalidEmployeeId">The invalid employee ID.</param>
    /// <param name="validationRule">The validation rule that was violated.</param>
    public InvalidEmployeeIdException(string message, string invalidEmployeeId, string validationRule)
        : base(message, "USER_INVALID_EMPLOYEE_ID")
    {
        InvalidEmployeeId = invalidEmployeeId ?? throw new ArgumentNullException(nameof(invalidEmployeeId));
        ValidationRule = validationRule ?? throw new ArgumentNullException(nameof(validationRule));

        WithDetail("InvalidEmployeeId", invalidEmployeeId);
        WithDetail("ValidationRule", validationRule);
        WithDetail("Field", "EmployeeId");
    }

    /// <summary>
    /// Creates an exception for an employee ID that is too long.
    /// </summary>
    /// <param name="employeeId">The employee ID that was too long.</param>
    /// <param name="maxLength">The maximum allowed length.</param>
    /// <returns>A new InvalidEmployeeIdException.</returns>
    public static InvalidEmployeeIdException TooLong(string employeeId, int maxLength)
    {
        return new InvalidEmployeeIdException(
            $"Employee ID cannot exceed {maxLength} characters.",
            employeeId ?? string.Empty,
            $"Employee ID cannot exceed {maxLength} characters");
    }

    /// <summary>
    /// Creates an exception for a duplicate employee ID.
    /// </summary>
    /// <param name="employeeId">The duplicate employee ID.</param>
    /// <returns>A new InvalidEmployeeIdException.</returns>
    public static InvalidEmployeeIdException Duplicate(string employeeId)
    {
        return new InvalidEmployeeIdException(
            $"Employee ID '{employeeId}' is already assigned to another user.",
            employeeId ?? string.Empty,
            "Employee ID must be unique");
    }
}
