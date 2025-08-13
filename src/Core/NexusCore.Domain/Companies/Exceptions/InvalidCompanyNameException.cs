using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Exceptions;

/// <summary>
/// Exception thrown when an invalid company name is provided.
/// </summary>
public sealed class InvalidCompanyNameException : DomainException
{
    /// <summary>
    /// The invalid company name that was provided.
    /// </summary>
    public string? ProvidedName { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidCompanyNameException"/> class.
    /// </summary>
    /// <param name="providedName">The invalid name that was provided.</param>
    public InvalidCompanyNameException(string? providedName)
        : base(
            GetMessage(providedName),
            "COMPANY_INVALID_NAME")
    {
        ProvidedName = providedName;
        WithDetail("ProvidedName", providedName ?? "null");
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidCompanyNameException"/> class with a custom message.
    /// </summary>
    /// <param name="message">The custom error message.</param>
    /// <param name="providedName">The invalid name that was provided.</param>
    public InvalidCompanyNameException(string message, string? providedName)
        : base(message, "COMPANY_INVALID_NAME")
    {
        ProvidedName = providedName;
        WithDetail("ProvidedName", providedName ?? "null");
    }

    private static string GetMessage(string? providedName)
    {
        if (string.IsNullOrEmpty(providedName))
        {
            return "Company name cannot be null or empty.";
        }

        if (providedName.Length < 2)
        {
            return $"Company name '{providedName}' is too short. Minimum length is 2 characters.";
        }

        if (providedName.Length > 200)
        {
            return $"Company name is too long. Maximum length is 200 characters. Provided length: {providedName.Length}.";
        }

        return $"Company name '{providedName}' is invalid.";
    }
}
