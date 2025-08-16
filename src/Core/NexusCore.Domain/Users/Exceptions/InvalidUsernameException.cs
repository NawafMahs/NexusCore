using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Exceptions;

/// <summary>
/// Exception thrown when a username is invalid.
/// </summary>
public sealed class InvalidUsernameException : DomainException
{
    /// <summary>
    /// The invalid username that caused the exception.
    /// </summary>
    public string InvalidUsername { get; }

    /// <summary>
    /// The validation rule that was violated.
    /// </summary>
    public string ValidationRule { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidUsernameException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="invalidUsername">The invalid username.</param>
    /// <param name="validationRule">The validation rule that was violated.</param>
    public InvalidUsernameException(string message, string invalidUsername, string validationRule)
        : base(message, "USER_INVALID_USERNAME")
    {
        InvalidUsername = invalidUsername ?? throw new ArgumentNullException(nameof(invalidUsername));
        ValidationRule = validationRule ?? throw new ArgumentNullException(nameof(validationRule));

        WithDetail("InvalidUsername", invalidUsername);
        WithDetail("ValidationRule", validationRule);
        WithDetail("Field", "Username");
    }

    /// <summary>
    /// Creates an exception for an empty username.
    /// </summary>
    /// <param name="username">The username that was empty.</param>
    /// <returns>A new InvalidUsernameException.</returns>
    public static InvalidUsernameException Empty(string username)
    {
        return new InvalidUsernameException(
            "Username cannot be empty or contain only whitespace.",
            username ?? string.Empty,
            "Username must not be empty");
    }

    /// <summary>
    /// Creates an exception for a username that is too short.
    /// </summary>
    /// <param name="username">The username that was too short.</param>
    /// <param name="minLength">The minimum required length.</param>
    /// <returns>A new InvalidUsernameException.</returns>
    public static InvalidUsernameException TooShort(string username, int minLength)
    {
        return new InvalidUsernameException(
            $"Username must be at least {minLength} characters long.",
            username ?? string.Empty,
            $"Username must be at least {minLength} characters");
    }

    /// <summary>
    /// Creates an exception for a username that is too long.
    /// </summary>
    /// <param name="username">The username that was too long.</param>
    /// <param name="maxLength">The maximum allowed length.</param>
    /// <returns>A new InvalidUsernameException.</returns>
    public static InvalidUsernameException TooLong(string username, int maxLength)
    {
        return new InvalidUsernameException(
            $"Username cannot exceed {maxLength} characters.",
            username ?? string.Empty,
            $"Username cannot exceed {maxLength} characters");
    }

    /// <summary>
    /// Creates an exception for a username with invalid characters.
    /// </summary>
    /// <param name="username">The username with invalid characters.</param>
    /// <returns>A new InvalidUsernameException.</returns>
    public static InvalidUsernameException InvalidCharacters(string username)
    {
        return new InvalidUsernameException(
            "Username can only contain letters, numbers, underscores, and hyphens.",
            username ?? string.Empty,
            "Username can only contain letters, numbers, underscores, and hyphens");
    }

    /// <summary>
    /// Creates an exception for a duplicate username.
    /// </summary>
    /// <param name="username">The duplicate username.</param>
    /// <returns>A new InvalidUsernameException.</returns>
    public static InvalidUsernameException Duplicate(string username)
    {
        return new InvalidUsernameException(
            $"Username '{username}' is already taken.",
            username ?? string.Empty,
            "Username must be unique");
    }
}
