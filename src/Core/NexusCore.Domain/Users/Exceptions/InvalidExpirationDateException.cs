using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Exceptions;

/// <summary>
/// Exception thrown when an expiration date is invalid.
/// </summary>
public sealed class InvalidExpirationDateException : DomainException
{
    /// <summary>
    /// The invalid expiration date that caused the exception.
    /// </summary>
    public DateTime? InvalidExpirationDate { get; }

    /// <summary>
    /// The validation rule that was violated.
    /// </summary>
    public string ValidationRule { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidExpirationDateException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="invalidExpirationDate">The invalid expiration date.</param>
    /// <param name="validationRule">The validation rule that was violated.</param>
    public InvalidExpirationDateException(string message, DateTime? invalidExpirationDate, string validationRule)
        : base(message, "USER_INVALID_EXPIRATION_DATE")
    {
        InvalidExpirationDate = invalidExpirationDate;
        ValidationRule = validationRule ?? throw new ArgumentNullException(nameof(validationRule));

        WithDetail("InvalidExpirationDate", invalidExpirationDate?.ToString("O") ?? "null");
        WithDetail("ValidationRule", validationRule);
        WithDetail("Field", "ExpiresAt");
    }

    /// <summary>
    /// Creates an exception for an expiration date in the past.
    /// </summary>
    /// <param name="expirationDate">The expiration date that was in the past.</param>
    /// <returns>A new InvalidExpirationDateException.</returns>
    public static InvalidExpirationDateException InThePast(DateTime expirationDate)
    {
        return new InvalidExpirationDateException(
            $"Expiration date '{expirationDate:yyyy-MM-dd}' cannot be in the past.",
            expirationDate,
            "Expiration date must be in the future");
    }

    /// <summary>
    /// Creates an exception for an expiration date that is too soon.
    /// </summary>
    /// <param name="expirationDate">The expiration date that was too soon.</param>
    /// <param name="minimumDays">The minimum number of days required.</param>
    /// <returns>A new InvalidExpirationDateException.</returns>
    public static InvalidExpirationDateException TooSoon(DateTime expirationDate, int minimumDays)
    {
        return new InvalidExpirationDateException(
            $"Expiration date must be at least {minimumDays} days in the future.",
            expirationDate,
            $"Expiration date must be at least {minimumDays} days in the future");
    }
}
