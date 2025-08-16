using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.Exceptions;

/// <summary>
/// Exception thrown when a user account operation fails.
/// </summary>
public sealed class UserAccountException : DomainException
{
    /// <summary>
    /// The username of the user account.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// The operation that failed.
    /// </summary>
    public string Operation { get; }

    /// <summary>
    /// The reason for the failure.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserAccountException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="username">The username of the user account.</param>
    /// <param name="operation">The operation that failed.</param>
    /// <param name="reason">The reason for the failure.</param>
    public UserAccountException(string message, string username, string operation, string reason)
        : base(message, "USER_ACCOUNT_ERROR")
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Operation = operation ?? throw new ArgumentNullException(nameof(operation));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));

        WithDetail("Username", username);
        WithDetail("Operation", operation);
        WithDetail("Reason", reason);
    }

    /// <summary>
    /// Creates an exception for an inactive account.
    /// </summary>
    /// <param name="username">The username of the inactive account.</param>
    /// <returns>A new UserAccountException.</returns>
    public static UserAccountException AccountInactive(string username)
    {
        return new UserAccountException(
            $"Cannot perform operation on inactive account '{username}'.",
            username,
            "Account Access",
            "Account is inactive");
    }

    /// <summary>
    /// Creates an exception for a locked account.
    /// </summary>
    /// <param name="username">The username of the locked account.</param>
    /// <returns>A new UserAccountException.</returns>
    public static UserAccountException AccountLocked(string username)
    {
        return new UserAccountException(
            $"Cannot perform operation on locked account '{username}'.",
            username,
            "Account Access",
            "Account is locked");
    }

    /// <summary>
    /// Creates an exception for an expired account.
    /// </summary>
    /// <param name="username">The username of the expired account.</param>
    /// <returns>A new UserAccountException.</returns>
    public static UserAccountException AccountExpired(string username)
    {
        return new UserAccountException(
            $"Cannot perform operation on expired account '{username}'.",
            username,
            "Account Access",
            "Account has expired");
    }

    /// <summary>
    /// Creates an exception for insufficient permissions.
    /// </summary>
    /// <param name="username">The username of the user.</param>
    /// <param name="operation">The operation that requires permissions.</param>
    /// <param name="requiredPermission">The required permission.</param>
    /// <returns>A new UserAccountException.</returns>
    public static UserAccountException InsufficientPermissions(string username, string operation, string requiredPermission)
    {
        return new UserAccountException(
            $"User '{username}' does not have permission to perform '{operation}'.",
            username,
            operation,
            $"Requires permission: {requiredPermission}");
    }
}
