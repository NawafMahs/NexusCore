using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a user account is locked.
/// </summary>
public sealed class UserLockedEvent : DomainEvent
{
    /// <summary>
    /// The username of the locked user.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// The reason for locking.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// Who locked the user account.
    /// </summary>
    public string LockedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserLockedEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the locked user.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="reason">The reason for locking.</param>
    /// <param name="lockedBy">Who locked the user account.</param>
    public UserLockedEvent(Guid userId, string username, string? reason, string lockedBy)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Reason = reason;
        LockedBy = lockedBy ?? throw new ArgumentNullException(nameof(lockedBy));

        AddMetadata("Username", username);
        AddMetadata("Reason", reason ?? "No reason provided");
        AddMetadata("LockedBy", lockedBy);
        AddMetadata("Action", "AccountLocked");
    }
}
