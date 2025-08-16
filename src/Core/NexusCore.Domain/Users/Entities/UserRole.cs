using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Users.Entities;

/// <summary>
/// Represents a role assigned to a user with permissions and metadata.
/// </summary>
public class UserRoleAssignment : BaseEntity
{
    /// <summary>
    /// Gets the user this role belongs to.
    /// </summary>
    public User User { get; private set; } = default!;

    /// <summary>
    /// Gets the user reference.
    /// </summary>
    public Guid UserRef { get; private set; }

    /// <summary>
    /// Gets the role name.
    /// </summary>
    public string Role { get; private set; } = default!;

    /// <summary>
    /// Gets the role description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets when this role was assigned.
    /// </summary>
    public DateTime AssignedAt { get; private set; }

    /// <summary>
    /// Gets who assigned this role.
    /// </summary>
    public string AssignedBy { get; private set; } = default!;

    /// <summary>
    /// Gets whether this role is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets when this role expires (if any).
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// Gets additional metadata for the role.
    /// </summary>
    public Dictionary<string, string> Metadata { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRoleAssignment"/> class.
    /// </summary>
    /// <param name="user">The user this role belongs to.</param>
    /// <param name="role">The role name.</param>
    /// <param name="assignedBy">Who assigned the role.</param>
    /// <param name="description">Optional role description.</param>
    /// <param name="expiresAt">Optional expiration date.</param>
    public UserRoleAssignment(User user, string role, string assignedBy, string? description = null, DateTime? expiresAt = null)
    {
        User = user ?? throw new ArgumentNullException(nameof(user));
        UserRef = user.Id;
        
        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("Role name cannot be empty.", nameof(role));
            
        Role = role.Trim();
        Description = description?.Trim();
        AssignedBy = assignedBy ?? throw new ArgumentNullException(nameof(assignedBy));
        AssignedAt = DateTime.UtcNow;
        IsActive = true;
        ExpiresAt = expiresAt;
        Metadata = new Dictionary<string, string>();
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected UserRoleAssignment() 
    {
        Metadata = new Dictionary<string, string>();
    }

    /// <summary>
    /// Sets the role description.
    /// </summary>
    /// <param name="description">The new description.</param>
    public void SetDescription(string? description)
    {
        Description = description?.Trim();
    }

    /// <summary>
    /// Sets the role expiration date.
    /// </summary>
    /// <param name="expiresAt">The new expiration date.</param>
    public void SetExpiration(DateTime? expiresAt)
    {
        if (expiresAt.HasValue && expiresAt.Value <= DateTime.UtcNow)
            throw new ArgumentException("Expiration date must be in the future.");

        ExpiresAt = expiresAt;
    }

    /// <summary>
    /// Activates the role.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Deactivates the role.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }

    /// <summary>
    /// Checks if the role has expired.
    /// </summary>
    /// <returns>True if the role has expired.</returns>
    public bool IsExpired()
    {
        return ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
    }

    /// <summary>
    /// Checks if the role is valid (active and not expired).
    /// </summary>
    /// <returns>True if the role is valid.</returns>
    public bool IsValid()
    {
        return IsActive && !IsExpired();
    }

    /// <summary>
    /// Adds metadata to the role.
    /// </summary>
    /// <param name="key">The metadata key.</param>
    /// <param name="value">The metadata value.</param>
    public void AddMetadata(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Metadata key cannot be empty.", nameof(key));

        Metadata[key] = value;
    }

    /// <summary>
    /// Removes metadata from the role.
    /// </summary>
    /// <param name="key">The metadata key to remove.</param>
    public void RemoveMetadata(string key)
    {
        Metadata.Remove(key);
    }

    /// <summary>
    /// Gets metadata value by key.
    /// </summary>
    /// <param name="key">The metadata key.</param>
    /// <returns>The metadata value or null if not found.</returns>
    public string? GetMetadata(string key)
    {
        return Metadata.TryGetValue(key, out var value) ? value : null;
    }
}