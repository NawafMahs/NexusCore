using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Exceptions;

/// <summary>
/// Exception thrown when a full name is invalid.
/// </summary>
public sealed class InvalidFullNameException : DomainException
{
    /// <summary>
    /// The invalid full name that caused the exception.
    /// </summary>
    public string InvalidFullName { get; }

    /// <summary>
    /// The validation rule that was violated.
    /// </summary>
    public string ValidationRule { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidFullNameException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="invalidFullName">The invalid full name.</param>
    /// <param name="validationRule">The validation rule that was violated.</param>
    public InvalidFullNameException(string message, string invalidFullName, string validationRule)
        : base(message, "USER_INVALID_FULL_NAME")
    {
        InvalidFullName = invalidFullName ?? throw new ArgumentNullException(nameof(invalidFullName));
        ValidationRule = validationRule ?? throw new ArgumentNullException(nameof(validationRule));

        WithDetail("InvalidFullName", invalidFullName);
        WithDetail("ValidationRule", validationRule);
        WithDetail("Field", "FullName");
    }

    /// <summary>
    /// Creates an exception for an empty full name.
    /// </summary>
    /// <param name="fullName">The full name that was empty.</param>
    /// <returns>A new InvalidFullNameException.</returns>
    public static InvalidFullNameException Empty(string fullName)
    {
        return new InvalidFullNameException(
            "Full name cannot be empty or contain only whitespace.",
            fullName ?? string.Empty,
            "Full name must not be empty");
    }

    /// <summary>
    /// Creates an exception for a full name that is too long.
    /// </summary>
    /// <param name="fullName">The full name that was too long.</param>
    /// <param name="maxLength">The maximum allowed length.</param>
    /// <returns>A new InvalidFullNameException.</returns>
    public static InvalidFullNameException TooLong(string fullName, int maxLength)
    {
        return new InvalidFullNameException(
            $"Full name cannot exceed {maxLength} characters.",
            fullName ?? string.Empty,
            $"Full name cannot exceed {maxLength} characters");
    }

    /// <summary>
    /// Creates an exception for a full name with invalid characters.
    /// </summary>
    /// <param name="fullName">The full name with invalid characters.</param>
    /// <returns>A new InvalidFullNameException.</returns>
    public static InvalidFullNameException InvalidCharacters(string fullName)
    {
        return new InvalidFullNameException(
            "Full name can only contain letters, spaces, hyphens, and apostrophes.",
            fullName ?? string.Empty,
            "Full name can only contain letters, spaces, hyphens, and apostrophes");
    }
}
