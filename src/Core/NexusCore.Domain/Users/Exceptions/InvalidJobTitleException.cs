using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Exceptions;

/// <summary>
/// Exception thrown when a job title is invalid.
/// </summary>
public sealed class InvalidJobTitleException : DomainException
{
    /// <summary>
    /// The invalid job title that caused the exception.
    /// </summary>
    public string InvalidJobTitle { get; }

    /// <summary>
    /// The validation rule that was violated.
    /// </summary>
    public string ValidationRule { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidJobTitleException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="invalidJobTitle">The invalid job title.</param>
    /// <param name="validationRule">The validation rule that was violated.</param>
    public InvalidJobTitleException(string message, string invalidJobTitle, string validationRule)
        : base(message, "USER_INVALID_JOB_TITLE")
    {
        InvalidJobTitle = invalidJobTitle ?? throw new ArgumentNullException(nameof(invalidJobTitle));
        ValidationRule = validationRule ?? throw new ArgumentNullException(nameof(validationRule));

        WithDetail("InvalidJobTitle", invalidJobTitle);
        WithDetail("ValidationRule", validationRule);
        WithDetail("Field", "JobTitle");
    }

    /// <summary>
    /// Creates an exception for a job title that is too long.
    /// </summary>
    /// <param name="jobTitle">The job title that was too long.</param>
    /// <param name="maxLength">The maximum allowed length.</param>
    /// <returns>A new InvalidJobTitleException.</returns>
    public static InvalidJobTitleException TooLong(string jobTitle, int maxLength)
    {
        return new InvalidJobTitleException(
            $"Job title cannot exceed {maxLength} characters.",
            jobTitle ?? string.Empty,
            $"Job title cannot exceed {maxLength} characters");
    }
}
