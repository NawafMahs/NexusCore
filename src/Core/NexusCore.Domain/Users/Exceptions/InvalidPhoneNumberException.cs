using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Exceptions;

/// <summary>
/// Exception thrown when a phone number is invalid.
/// </summary>
public sealed class InvalidPhoneNumberException : DomainException
{
    /// <summary>
    /// The invalid phone number that caused the exception.
    /// </summary>
    public string InvalidPhoneNumber { get; }

    /// <summary>
    /// The validation rule that was violated.
    /// </summary>
    public string ValidationRule { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidPhoneNumberException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="invalidPhoneNumber">The invalid phone number.</param>
    /// <param name="validationRule">The validation rule that was violated.</param>
    public InvalidPhoneNumberException(string message, string invalidPhoneNumber, string validationRule)
        : base(message, "USER_INVALID_PHONE_NUMBER")
    {
        InvalidPhoneNumber = invalidPhoneNumber ?? throw new ArgumentNullException(nameof(invalidPhoneNumber));
        ValidationRule = validationRule ?? throw new ArgumentNullException(nameof(validationRule));

        WithDetail("InvalidPhoneNumber", invalidPhoneNumber);
        WithDetail("ValidationRule", validationRule);
        WithDetail("Field", "PhoneNumber");
    }

    /// <summary>
    /// Creates an exception for a phone number that is too long.
    /// </summary>
    /// <param name="phoneNumber">The phone number that was too long.</param>
    /// <param name="maxLength">The maximum allowed length.</param>
    /// <returns>A new InvalidPhoneNumberException.</returns>
    public static InvalidPhoneNumberException TooLong(string phoneNumber, int maxLength)
    {
        return new InvalidPhoneNumberException(
            $"Phone number cannot exceed {maxLength} characters.",
            phoneNumber ?? string.Empty,
            $"Phone number cannot exceed {maxLength} characters");
    }

    /// <summary>
    /// Creates an exception for a phone number with invalid format.
    /// </summary>
    /// <param name="phoneNumber">The phone number with invalid format.</param>
    /// <returns>A new InvalidPhoneNumberException.</returns>
    public static InvalidPhoneNumberException InvalidFormat(string phoneNumber)
    {
        return new InvalidPhoneNumberException(
            "Phone number format is invalid.",
            phoneNumber ?? string.Empty,
            "Phone number must be in valid format");
    }
}
