using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a user account is activated.
/// </summary>
public sealed class UserActivatedEvent : DomainEvent
{
    /// <summary>
    /// The username of the activated user.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// Who activated the user account.
    /// </summary>
    public string ActivatedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserActivatedEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the activated user.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="activatedBy">Who activated the user account.</param>
    public UserActivatedEvent(Guid userId, string username, string activatedBy)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        ActivatedBy = activatedBy ?? throw new ArgumentNullException(nameof(activatedBy));

        AddMetadata("Username", username);
        AddMetadata("ActivatedBy", activatedBy);
        AddMetadata("Action", "AccountActivated");
    }
}
