using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Users.Entities;

/// <summary>
/// Represents a user login session with tracking and security information.
/// </summary>
public class UserSession : BaseEntity
{
    /// <summary>
    /// Gets the user this session belongs to.
    /// </summary>
    public User User { get; private set; } = default!;

    /// <summary>
    /// Gets the user reference.
    /// </summary>
    public Guid UserRef { get; private set; }

    /// <summary>
    /// Gets the IP address where the session was created.
    /// </summary>
    public string IpAddress { get; private set; } = default!;

    /// <summary>
    /// Gets the user agent string from the browser/client.
    /// </summary>
    public string? UserAgent { get; private set; }

    /// <summary>
    /// Gets when the session was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets when the session was last accessed.
    /// </summary>
    public DateTime LastAccessedAt { get; private set; }

    /// <summary>
    /// Gets when the session expires.
    /// </summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>
    /// Gets whether the session is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets when the session was terminated.
    /// </summary>
    public DateTime? TerminatedAt { get; private set; }

    /// <summary>
    /// Gets the reason why the session was terminated.
    /// </summary>
    public string? TerminationReason { get; private set; }

    /// <summary>
    /// Gets the session token (hashed).
    /// </summary>
    public string SessionToken { get; private set; } = default!;

    /// <summary>
    /// Gets the refresh token (hashed).
    /// </summary>
    public string? RefreshToken { get; private set; }

    /// <summary>
    /// Gets additional session metadata.
    /// </summary>
    public Dictionary<string, string> Metadata { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserSession"/> class.
    /// </summary>
    /// <param name="user">The user this session belongs to.</param>
    /// <param name="ipAddress">The IP address where the session was created.</param>
    /// <param name="userAgent">The user agent string.</param>
    /// <param name="sessionDurationHours">Session duration in hours (default: 8 hours).</param>
    public UserSession(User user, string ipAddress, string? userAgent = null, int sessionDurationHours = 8)
    {
        User = user ?? throw new ArgumentNullException(nameof(user));
        UserRef = user.Id;
        
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP address cannot be empty.", nameof(ipAddress));
            
        IpAddress = ipAddress.Trim();
        UserAgent = userAgent?.Trim();
        CreatedAt = DateTime.UtcNow;
        LastAccessedAt = DateTime.UtcNow;
        ExpiresAt = DateTime.UtcNow.AddHours(sessionDurationHours);
        IsActive = true;
        
        // Generate session token (in real implementation, this would be hashed)
        SessionToken = GenerateSessionToken();
        RefreshToken = GenerateRefreshToken();
        Metadata = new Dictionary<string, string>();
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected UserSession() 
    {
        Metadata = new Dictionary<string, string>();
    }

    /// <summary>
    /// Refreshes the session activity.
    /// </summary>
    /// <param name="extendByHours">Optional hours to extend the session.</param>
    public void Refresh(int extendByHours = 0)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot refresh an inactive session.");

        LastAccessedAt = DateTime.UtcNow;
        
        if (extendByHours > 0)
        {
            ExpiresAt = ExpiresAt.AddHours(extendByHours);
        }
    }

    /// <summary>
    /// Terminates the session.
    /// </summary>
    /// <param name="reason">Reason for termination.</param>
    public void Terminate(string? reason = null)
    {
        if (!IsActive) return; // Idempotent

        IsActive = false;
        TerminatedAt = DateTime.UtcNow;
        TerminationReason = reason;
    }

    /// <summary>
    /// Checks if the session has expired.
    /// </summary>
    /// <returns>True if the session has expired.</returns>
    public bool IsExpired()
    {
        return DateTime.UtcNow > ExpiresAt;
    }

    /// <summary>
    /// Checks if the session is valid (active and not expired).
    /// </summary>
    /// <returns>True if the session is valid.</returns>
    public bool IsValid()
    {
        return IsActive && !IsExpired();
    }

    /// <summary>
    /// Gets the session duration.
    /// </summary>
    /// <returns>Session duration as TimeSpan.</returns>
    public TimeSpan GetDuration()
    {
        var endTime = TerminatedAt ?? DateTime.UtcNow;
        return endTime - CreatedAt;
    }

    /// <summary>
    /// Gets the time remaining until expiration.
    /// </summary>
    /// <returns>Time remaining as TimeSpan, or TimeSpan.Zero if expired.</returns>
    public TimeSpan GetTimeRemaining()
    {
        if (IsExpired())
            return TimeSpan.Zero;
            
        return ExpiresAt - DateTime.UtcNow;
    }

    /// <summary>
    /// Adds metadata to the session.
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
    /// Removes metadata from the session.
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
    /// Validates the session token.
    /// </summary>
    /// <param name="token">The token to validate.</param>
    /// <returns>True if the token is valid.</returns>
    public bool ValidateToken(string token)
    {
        return SessionToken == token && IsValid();
    }

    /// <summary>
    /// Validates the refresh token.
    /// </summary>
    /// <param name="token">The refresh token to validate.</param>
    /// <returns>True if the refresh token is valid.</returns>
    public bool ValidateRefreshToken(string token)
    {
        return RefreshToken == token && IsValid();
    }

    /// <summary>
    /// Generates a new session token.
    /// </summary>
    /// <returns>A new session token.</returns>
    private static string GenerateSessionToken()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Replace("/", "_").Replace("+", "-").Substring(0, 22);
    }

    /// <summary>
    /// Generates a new refresh token.
    /// </summary>
    /// <returns>A new refresh token.</returns>
    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Replace("/", "_").Replace("+", "-").Substring(0, 22);
    }
}
