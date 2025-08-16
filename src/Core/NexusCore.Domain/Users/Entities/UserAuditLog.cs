using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Users.Entities;

/// <summary>
/// Represents an audit log entry for user actions and changes.
/// </summary>
public class UserAuditLog : BaseEntity
{
    /// <summary>
    /// Gets the user this audit log belongs to.
    /// </summary>
    public User User { get; private set; } = default!;

    /// <summary>
    /// Gets the user reference.
    /// </summary>
    public Guid UserRef { get; private set; }

    /// <summary>
    /// Gets the audit message.
    /// </summary>
    public string Message { get; private set; } = default!;

    /// <summary>
    /// Gets the audit category.
    /// </summary>
    public string Category { get; private set; } = default!;

    /// <summary>
    /// Gets the action performed.
    /// </summary>
    public string Action { get; private set; } = default!;

    /// <summary>
    /// Gets who performed the action.
    /// </summary>
    public string PerformedBy { get; private set; } = default!;

    /// <summary>
    /// Gets when the action was performed.
    /// </summary>
    public DateTime PerformedAt { get; private set; }

    /// <summary>
    /// Gets additional details about the action.
    /// </summary>
    public string? Details { get; private set; }

    /// <summary>
    /// Gets the IP address where the action was performed.
    /// </summary>
    public string? IpAddress { get; private set; }

    /// <summary>
    /// Gets the user agent string from the browser/client.
    /// </summary>
    public string? UserAgent { get; private set; }

    /// <summary>
    /// Gets the severity level of the audit entry.
    /// </summary>
    public string Severity { get; private set; } = "Info";

    /// <summary>
    /// Gets additional metadata for the audit entry.
    /// </summary>
    public Dictionary<string, string> Metadata { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserAuditLog"/> class.
    /// </summary>
    /// <param name="user">The user this audit log belongs to.</param>
    /// <param name="message">The audit message.</param>
    /// <param name="category">The audit category.</param>
    /// <param name="action">The action performed.</param>
    /// <param name="performedBy">Who performed the action.</param>
    /// <param name="details">Additional details about the action.</param>
    /// <param name="ipAddress">IP address where the action was performed.</param>
    /// <param name="userAgent">User agent string.</param>
    /// <param name="severity">Severity level of the audit entry.</param>
    public UserAuditLog(
        User user, 
        string message, 
        string category, 
        string action, 
        string performedBy, 
        string? details = null, 
        string? ipAddress = null, 
        string? userAgent = null, 
        string severity = "Info")
    {
        User = user ?? throw new ArgumentNullException(nameof(user));
        UserRef = user.Id;
        
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Audit message cannot be empty.", nameof(message));
            
        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Audit category cannot be empty.", nameof(category));
            
        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("Audit action cannot be empty.", nameof(action));
            
        if (string.IsNullOrWhiteSpace(performedBy))
            throw new ArgumentException("Performed by cannot be empty.", nameof(performedBy));

        Message = message.Trim();
        Category = category.Trim();
        Action = action.Trim();
        PerformedBy = performedBy.Trim();
        Details = details?.Trim();
        IpAddress = ipAddress?.Trim();
        UserAgent = userAgent?.Trim();
        Severity = severity.Trim();
        PerformedAt = DateTime.UtcNow;
        Metadata = new Dictionary<string, string>();
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected UserAuditLog() 
    {
        Metadata = new Dictionary<string, string>();
    }

    /// <summary>
    /// Sets the severity level of the audit entry.
    /// </summary>
    /// <param name="severity">The new severity level.</param>
    public void SetSeverity(string severity)
    {
        if (string.IsNullOrWhiteSpace(severity))
            throw new ArgumentException("Severity cannot be empty.", nameof(severity));

        Severity = severity.Trim();
    }

    /// <summary>
    /// Sets additional details about the action.
    /// </summary>
    /// <param name="details">The new details.</param>
    public void SetDetails(string? details)
    {
        Details = details?.Trim();
    }

    /// <summary>
    /// Sets the IP address where the action was performed.
    /// </summary>
    /// <param name="ipAddress">The new IP address.</param>
    public void SetIpAddress(string? ipAddress)
    {
        IpAddress = ipAddress?.Trim();
    }

    /// <summary>
    /// Sets the user agent string.
    /// </summary>
    /// <param name="userAgent">The new user agent string.</param>
    public void SetUserAgent(string? userAgent)
    {
        UserAgent = userAgent?.Trim();
    }

    /// <summary>
    /// Adds metadata to the audit entry.
    /// </summary>
    /// <param name="key">The metadata key.</param>
    /// <param name="value">The metadata value.</param>
    public void AddMetadata(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Metadata key cannot be empty.", nameof(key));

        Metadata[key] = value;
    }

    /// <summary>
    /// Removes metadata from the audit entry.
    /// </summary>
    /// <param name="key">The metadata key to remove.</param>
    public void RemoveMetadata(string key)
    {
        Metadata.Remove(key);
    }

    /// <summary>
    /// Gets metadata value by key.
    /// </summary>
    /// <param name="key">The metadata key.</param>
    /// <returns>The metadata value or null if not found.</returns>
    public string? GetMetadata(string key)
    {
        return Metadata.TryGetValue(key, out var value) ? value : null;
    }

    /// <summary>
    /// Checks if this audit entry is high severity.
    /// </summary>
    /// <returns>True if the entry is high severity.</returns>
    public bool IsHighSeverity()
    {
        return Severity.Equals("High", StringComparison.OrdinalIgnoreCase) ||
               Severity.Equals("Critical", StringComparison.OrdinalIgnoreCase) ||
               Severity.Equals("Error", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gets the formatted audit message with context.
    /// </summary>
    /// <returns>Formatted audit message.</returns>
    public string GetFormattedMessage()
    {
        var baseMessage = $"[{Category}] {Action}: {Message}";
        
        if (!string.IsNullOrEmpty(Details))
        {
            baseMessage += $" - {Details}";
        }
        
        if (!string.IsNullOrEmpty(IpAddress))
        {
            baseMessage += $" (IP: {IpAddress})";
        }
        
        return baseMessage;
    }

    /// <summary>
    /// Gets the age of the audit entry.
    /// </summary>
    /// <returns>Age as TimeSpan.</returns>
    public TimeSpan GetAge()
    {
        return DateTime.UtcNow - PerformedAt;
    }

    /// <summary>
    /// Checks if the audit entry is older than a specified duration.
    /// </summary>
    /// <param name="duration">The duration to check against.</param>
    /// <returns>True if the entry is older than the specified duration.</returns>
    public bool IsOlderThan(TimeSpan duration)
    {
        return GetAge() > duration;
    }
}
