using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a role is removed from a user.
/// </summary>
public sealed class UserRoleRemovedEvent : DomainEvent
{
    /// <summary>
    /// The username of the user.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// The role that was removed.
    /// </summary>
    public string Role { get; }

    /// <summary>
    /// Who removed the role.
    /// </summary>
    public string RemovedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRoleRemovedEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the user.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="role">The role that was removed.</param>
    /// <param name="removedBy">Who removed the role.</param>
    public UserRoleRemovedEvent(Guid userId, string username, string role, string removedBy)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Role = role ?? throw new ArgumentNullException(nameof(role));
        RemovedBy = removedBy ?? throw new ArgumentNullException(nameof(removedBy));

        AddMetadata("Username", username);
        AddMetadata("Role", role);
        AddMetadata("RemovedBy", removedBy);
        AddMetadata("Action", "RoleRemoved");
        AddMetadata("Timestamp", DateTime.UtcNow.ToString("O"));
    }
}
