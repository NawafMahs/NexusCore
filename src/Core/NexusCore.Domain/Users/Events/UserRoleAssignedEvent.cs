using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a role is assigned to a user.
/// </summary>
public sealed class UserRoleAssignedEvent : DomainEvent
{
    /// <summary>
    /// The username of the user.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// The role that was assigned.
    /// </summary>
    public string Role { get; }

    /// <summary>
    /// Who assigned the role.
    /// </summary>
    public string AssignedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRoleAssignedEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the user.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="role">The role that was assigned.</param>
    /// <param name="assignedBy">Who assigned the role.</param>
    public UserRoleAssignedEvent(Guid userId, string username, string role, string assignedBy)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Role = role ?? throw new ArgumentNullException(nameof(role));
        AssignedBy = assignedBy ?? throw new ArgumentNullException(nameof(assignedBy));

        AddMetadata("Username", username);
        AddMetadata("Role", role);
        AddMetadata("AssignedBy", assignedBy);
        AddMetadata("Action", "RoleAssigned");
        AddMetadata("Timestamp", DateTime.UtcNow.ToString("O"));
    }
}
