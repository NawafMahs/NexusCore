using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a user logs out.
/// </summary>
public sealed class UserLoggedOutEvent : DomainEvent
{
    /// <summary>
    /// The username of the logged-out user.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// The ID of the session that was terminated.
    /// </summary>
    public Guid SessionId { get; }

    /// <summary>
    /// The reason for logout.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserLoggedOutEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the logged-out user.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="sessionId">The ID of the session that was terminated.</param>
    /// <param name="reason">The reason for logout.</param>
    public UserLoggedOutEvent(Guid userId, string username, Guid sessionId, string? reason)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        SessionId = sessionId;
        Reason = reason;

        AddMetadata("Username", username);
        AddMetadata("SessionId", sessionId.ToString());
        AddMetadata("Reason", reason ?? "User logout");
        AddMetadata("Action", "UserLoggedOut");
        AddMetadata("LogoutTime", DateTime.UtcNow.ToString("O"));
    }
}
