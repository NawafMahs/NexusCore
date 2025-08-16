using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Events;

/// <summary>
/// Event raised when a user successfully logs in.
/// </summary>
public sealed class UserLoggedInEvent : DomainEvent
{
    /// <summary>
    /// The username of the logged-in user.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// The IP address where the login occurred.
    /// </summary>
    public string IpAddress { get; }

    /// <summary>
    /// The user agent string from the browser/client.
    /// </summary>
    public string? UserAgent { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserLoggedInEvent"/> class.
    /// </summary>
    /// <param name="userId">The ID of the logged-in user.</param>
    /// <param name="username">The username of the user.</param>
    /// <param name="ipAddress">The IP address where the login occurred.</param>
    /// <param name="userAgent">The user agent string.</param>
    public UserLoggedInEvent(Guid userId, string username, string ipAddress, string? userAgent)
        : base(userId, "User")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        IpAddress = ipAddress ?? throw new ArgumentNullException(nameof(ipAddress));
        UserAgent = userAgent;

        AddMetadata("Username", username);
        AddMetadata("IpAddress", ipAddress);
        AddMetadata("UserAgent", userAgent ?? "Unknown");
        AddMetadata("Action", "UserLoggedIn");
        AddMetadata("LoginTime", DateTime.UtcNow.ToString("O"));
    }
}
