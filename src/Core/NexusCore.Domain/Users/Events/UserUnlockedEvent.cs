using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a user account is unlocked.
/// </summary>
public sealed class UserUnlockedEvent : DomainEvent
{
    /// <summary>
    /// The username of the unlocked user.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// Who unlocked the user account.
    /// </summary>
    public string UnlockedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserUnlockedEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the unlocked user.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="unlockedBy">Who unlocked the user account.</param>
    public UserUnlockedEvent(Guid userId, string username, string unlockedBy)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        UnlockedBy = unlockedBy ?? throw new ArgumentNullException(nameof(unlockedBy));

        AddMetadata("Username", username);
        AddMetadata("UnlockedBy", unlockedBy);
        AddMetadata("Action", "AccountUnlocked");
    }
}
