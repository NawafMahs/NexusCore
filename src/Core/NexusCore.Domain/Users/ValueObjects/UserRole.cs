using NexusCore.Domain.Common;

namespace NexusCore.Domain.Users.ValueObjects;

/// <summary>
/// Represents a user role with predefined roles and factory methods.
/// </summary>
public class UserRole : ValueObject
{
    /// <summary>
    /// Gets the role name.
    /// </summary>
    public string Role { get; }

    /// <summary>
    /// Gets the role description.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Gets the role permissions.
    /// </summary>
    public IReadOnlyCollection<string> Permissions { get; }

    /// <summary>
    /// Gets whether this is a system role.
    /// </summary>
    public bool IsSystemRole { get; }

    // Predefined roles
    public static readonly UserRole SuperAdmin = new("SuperAdmin", "Super Administrator with full system access", true, 
        new[] { "*" }); // All permissions

    public static readonly UserRole Admin = new("Admin", "System Administrator with administrative access", true,
        new[] { "Users.*", "Companies.*", "Machines.*", "Sensors.*", "Recipes.*", "Reports.*" });

    public static readonly UserRole Manager = new("Manager", "Department Manager with oversight capabilities", true,
        new[] { "Users.Read", "Companies.Read", "Machines.*", "Sensors.*", "Recipes.*", "Reports.Read" });

    public static readonly UserRole Operator = new("Operator", "Machine Operator with production capabilities", true,
        new[] { "Machines.Read", "Machines.Operate", "Sensors.Read", "Recipes.Read", "Reports.Read" });

    public static readonly UserRole Technician = new("Technician", "Maintenance Technician with maintenance access", true,
        new[] { "Machines.Read", "Machines.Maintain", "Sensors.Read", "Sensors.Calibrate", "Reports.Read" });

    public static readonly UserRole Viewer = new("Viewer", "Read-only access to system information", true,
        new[] { "Companies.Read", "Machines.Read", "Sensors.Read", "Recipes.Read", "Reports.Read" });

    public static readonly UserRole User = new("User", "Basic user with limited access", true,
        new[] { "Profile.Read", "Profile.Update" });

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRole"/> class.
    /// </summary>
    /// <param name="role">The role name.</param>
    /// <param name="description">The role description.</param>
    /// <param name="isSystemRole">Whether this is a system role.</param>
    /// <param name="permissions">The role permissions.</param>
    public UserRole(string role, string description, bool isSystemRole, IEnumerable<string> permissions)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("Role name cannot be empty.", nameof(role));

        Role = role.Trim();
        Description = description?.Trim() ?? string.Empty;
        IsSystemRole = isSystemRole;
        Permissions = permissions?.ToList().AsReadOnly() ?? new List<string>().AsReadOnly();
    }

    /// <summary>
    /// Creates a custom user role.
    /// </summary>
    /// <param name="role">The role name.</param>
    /// <param name="description">The role description.</param>
    /// <param name="permissions">The role permissions.</param>
    /// <returns>A new custom user role.</returns>
    public static UserRole CreateCustom(string role, string description, IEnumerable<string> permissions)
    {
        return new UserRole(role, description, false, permissions);
    }

    /// <summary>
    /// Creates a role with specific permissions.
    /// </summary>
    /// <param name="role">The role name.</param>
    /// <param name="description">The role description.</param>
    /// <param name="permissions">The role permissions.</param>
    /// <returns>A new user role.</returns>
    public static UserRole Create(string role, string description, params string[] permissions)
    {
        return new UserRole(role, description, false, permissions);
    }

    /// <summary>
    /// Gets all predefined system roles.
    /// </summary>
    /// <returns>Collection of all system roles.</returns>
    public static IEnumerable<UserRole> GetAllSystemRoles()
    {
        return new[]
        {
            SuperAdmin,
            Admin,
            Manager,
            Operator,
            Technician,
            Viewer,
            User
        };
    }

    /// <summary>
    /// Gets a role by name.
    /// </summary>
    /// <param name="roleName">The role name to find.</param>
    /// <returns>The user role or null if not found.</returns>
    public static UserRole? GetByName(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            return null;

        return GetAllSystemRoles().FirstOrDefault(r => 
            r.Role.Equals(roleName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Checks if the role has a specific permission.
    /// </summary>
    /// <param name="permission">The permission to check.</param>
    /// <returns>True if the role has the permission.</returns>
    public bool HasPermission(string permission)
    {
        if (string.IsNullOrWhiteSpace(permission))
            return false;

        return Permissions.Any(p => 
            p == "*" || // SuperAdmin has all permissions
            p.Equals(permission, StringComparison.OrdinalIgnoreCase) ||
            (p.EndsWith(".*") && permission.StartsWith(p.Substring(0, p.Length - 2), StringComparison.OrdinalIgnoreCase)));
    }

    /// <summary>
    /// Checks if the role has any of the specified permissions.
    /// </summary>
    /// <param name="permissions">The permissions to check.</param>
    /// <returns>True if the role has any of the permissions.</returns>
    public bool HasAnyPermission(params string[] permissions)
    {
        return permissions.Any(HasPermission);
    }

    /// <summary>
    /// Checks if the role has all of the specified permissions.
    /// </summary>
    /// <param name="permissions">The permissions to check.</param>
    /// <returns>True if the role has all of the permissions.</returns>
    public bool HasAllPermissions(params string[] permissions)
    {
        return permissions.All(HasPermission);
    }

    /// <summary>
    /// Gets the role display name.
    /// </summary>
    /// <returns>Formatted role display name.</returns>
    public string GetDisplayName()
    {
        return $"{Role} - {Description}";
    }

    /// <summary>
    /// Gets the role summary.
    /// </summary>
    /// <returns>Role summary with permissions count.</returns>
    public string GetSummary()
    {
        var permissionCount = Permissions.Count;
        var permissionText = permissionCount == 1 ? "permission" : "permissions";
        return $"{Role} ({permissionCount} {permissionText})";
    }

    /// <summary>
    /// Checks if this role can manage other roles.
    /// </summary>
    /// <returns>True if the role can manage other roles.</returns>
    public bool CanManageRoles()
    {
        return HasPermission("Users.*") || HasPermission("Users.ManageRoles");
    }

    /// <summary>
    /// Checks if this role can manage users.
    /// </summary>
    /// <returns>True if the role can manage users.</returns>
    public bool CanManageUsers()
    {
        return HasPermission("Users.*") || HasPermission("Users.Manage");
    }

    /// <summary>
    /// Checks if this role can access administrative functions.
    /// </summary>
    /// <returns>True if the role has administrative access.</returns>
    public bool IsAdministrative()
    {
        return Role.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
               Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
               Role.Equals("Manager", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Checks if this role is read-only.
    /// </summary>
    /// <returns>True if the role is read-only.</returns>
    public bool IsReadOnly()
    {
        return Role.Equals("Viewer", StringComparison.OrdinalIgnoreCase);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Role;
        yield return Description;
        yield return IsSystemRole;
        
        foreach (var permission in Permissions.OrderBy(p => p))
        {
            yield return permission;
        }
    }

    public override string ToString()
    {
        return Role;
    }
}
