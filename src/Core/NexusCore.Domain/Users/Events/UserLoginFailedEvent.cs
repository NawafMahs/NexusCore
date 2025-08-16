using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a user login attempt fails.
/// </summary>
public sealed class UserLoginFailedEvent : DomainEvent
{
    /// <summary>
    /// The username of the user who failed to login.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// The reason for the login failure.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// The IP address where the failed attempt occurred.
    /// </summary>
    public string IpAddress { get; }

    /// <summary>
    /// The number of consecutive failed attempts.
    /// </summary>
    public int FailedAttempts { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserLoginFailedEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the user who failed to login.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="reason">The reason for the login failure.</param>
    /// <param name="ipAddress">The IP address where the failed attempt occurred.</param>
    /// <param name="failedAttempts">The number of consecutive failed attempts.</param>
    public UserLoginFailedEvent(Guid userId, string username, string reason, string ipAddress, int failedAttempts)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
        IpAddress = ipAddress ?? throw new ArgumentNullException(nameof(ipAddress));
        FailedAttempts = failedAttempts;

        AddMetadata("Username", username);
        AddMetadata("Reason", reason);
        AddMetadata("IpAddress", ipAddress);
        AddMetadata("FailedAttempts", failedAttempts.ToString());
        AddMetadata("Action", "LoginFailed");
        AddMetadata("Timestamp", DateTime.UtcNow.ToString("O"));
    }
}
