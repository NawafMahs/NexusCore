using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a user account is deactivated.
/// </summary>
public sealed class UserDeactivatedEvent : DomainEvent
{
    /// <summary>
    /// The username of the deactivated user.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// The reason for deactivation.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// Who deactivated the user account.
    /// </summary>
    public string DeactivatedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserDeactivatedEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the deactivated user.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="reason">The reason for deactivation.</param>
    /// <param name="deactivatedBy">Who deactivated the user account.</param>
    public UserDeactivatedEvent(Guid userId, string username, string? reason, string deactivatedBy)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Reason = reason;
        DeactivatedBy = deactivatedBy ?? throw new ArgumentNullException(nameof(deactivatedBy));

        AddMetadata("Username", username);
        AddMetadata("Reason", reason ?? "No reason provided");
        AddMetadata("DeactivatedBy", deactivatedBy);
        AddMetadata("Action", "AccountDeactivated");
    }
}
