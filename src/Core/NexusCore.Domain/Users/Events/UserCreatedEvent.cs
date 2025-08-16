using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a new user is created in the system.
/// </summary>
public sealed class UserCreatedEvent : DomainEvent
{
    /// <summary>
    /// The username of the created user.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// The email address of the created user.
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// The full name of the created user.
    /// </summary>
    public string FullName { get; }

    /// <summary>
    /// Who created the user.
    /// </summary>
    public string CreatedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserCreatedEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the created user.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="email">The email address of the user.</param>
    /// <param name="fullName">The full name of the user.</param>
    /// <param name="createdBy">Who created the user.</param>
    public UserCreatedEvent(Guid userId, string username, string email, string fullName, string createdBy)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
        CreatedBy = createdBy ?? throw new ArgumentNullException(nameof(createdBy));

        AddMetadata("Username", username);
        AddMetadata("Email", email);
        AddMetadata("FullName", fullName);
        AddMetadata("CreatedBy", createdBy);
    }
}
