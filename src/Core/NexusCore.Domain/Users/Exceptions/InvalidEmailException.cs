using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Exceptions;

/// <summary>
/// Exception thrown when an email address is invalid.
/// </summary>
public sealed class InvalidEmailException : DomainException
{
    /// <summary>
    /// The invalid email that caused the exception.
    /// </summary>
    public string InvalidEmail { get; }

    /// <summary>
    /// The validation rule that was violated.
    /// </summary>
    public string ValidationRule { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidEmailException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="invalidEmail">The invalid email.</param>
    /// <param name="validationRule">The validation rule that was violated.</param>
    public InvalidEmailException(string message, string invalidEmail, string validationRule)
        : base(message, "USER_INVALID_EMAIL")
    {
        InvalidEmail = invalidEmail ?? throw new ArgumentNullException(nameof(invalidEmail));
        ValidationRule = validationRule ?? throw new ArgumentNullException(nameof(validationRule));

        WithDetail("InvalidEmail", invalidEmail);
        WithDetail("ValidationRule", validationRule);
        WithDetail("Field", "Email");
    }

    /// <summary>
    /// Creates an exception for an empty email.
    /// </summary>
    /// <param name="email">The email that was empty.</param>
    /// <returns>A new InvalidEmailException.</returns>
    public static InvalidEmailException Empty(string email)
    {
        return new InvalidEmailException(
            "Email address cannot be empty or contain only whitespace.",
            email ?? string.Empty,
            "Email must not be empty");
    }

    /// <summary>
    /// Creates an exception for an email that is too long.
    /// </summary>
    /// <param name="email">The email that was too long.</param>
    /// <param name="maxLength">The maximum allowed length.</param>
    /// <returns>A new InvalidEmailException.</returns>
    public static InvalidEmailException TooLong(string email, int maxLength)
    {
        return new InvalidEmailException(
            $"Email address cannot exceed {maxLength} characters.",
            email ?? string.Empty,
            $"Email cannot exceed {maxLength} characters");
    }

    /// <summary>
    /// Creates an exception for an email with invalid format.
    /// </summary>
    /// <param name="email">The email with invalid format.</param>
    /// <returns>A new InvalidEmailException.</returns>
    public static InvalidEmailException InvalidFormat(string email)
    {
        return new InvalidEmailException(
            "Email address format is invalid.",
            email ?? string.Empty,
            "Email must be in valid format (e.g., user@domain.com)");
    }

    /// <summary>
    /// Creates an exception for a duplicate email.
    /// </summary>
    /// <param name="email">The duplicate email.</param>
    /// <returns>A new InvalidEmailException.</returns>
    public static InvalidEmailException Duplicate(string email)
    {
        return new InvalidEmailException(
            $"Email address '{email}' is already registered.",
            email ?? string.Empty,
            "Email must be unique");
    }
}
