namespace NexusCore.Domain.Common;

/// <summary>
/// Base class for all domain exceptions.
/// </summary>
public abstract class DomainException : Exception
{
    /// <summary>
    /// A code that can be used to identify the type of error.
    /// </summary>
    public string ErrorCode { get; }

    /// <summary>
    /// Additional details about the error.
    /// </summary>
    public Dictionary<string, object> Details { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="errorCode">The error code.</param>
    protected DomainException(string message, string errorCode) 
        : base(message)
    {
        ErrorCode = errorCode ?? throw new ArgumentNullException(nameof(errorCode));
        Details = new Dictionary<string, object>();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="errorCode">The error code.</param>
    /// <param name="innerException">The inner exception.</param>
    protected DomainException(string message, string errorCode, Exception innerException) 
        : base(message, innerException)
    {
        ErrorCode = errorCode ?? throw new ArgumentNullException(nameof(errorCode));
        Details = new Dictionary<string, object>();
    }

    /// <summary>
    /// Adds a detail to the exception.
    /// </summary>
    /// <param name="key">The detail key.</param>
    /// <param name="value">The detail value.</param>
    /// <returns>The exception for fluent configuration.</returns>
    public DomainException WithDetail(string key, object value)
    {
        Details[key] = value;
        return this;
    }

    /// <summary>
    /// Gets a formatted error message including the error code.
    /// </summary>
    /// <returns>The formatted message.</returns>
    public string GetFormattedMessage()
    {
        return $"[{ErrorCode}] {Message}";
    }
}


