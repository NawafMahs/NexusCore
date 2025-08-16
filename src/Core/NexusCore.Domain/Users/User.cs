using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Common;
using NexusCore.Domain.Users.Events;
using NexusCore.Domain.Users.Exceptions;
using NexusCore.Domain.Users.ValueObjects;
using NexusCore.Domain.Users.Entities;

namespace NexusCore.Domain.Users;

/// <summary>
/// Represents a user in the system with authentication, roles, and audit capabilities.
/// Aggregate root for the User aggregate.
/// </summary>
public class User : AggregateRoot
{
    private readonly List<UserRoleAssignment> _roles = new();
    private readonly List<UserSession> _sessions = new();
    private readonly List<UserAuditLog> _auditLogs = new();

    /// <summary>
    /// Gets the unique username for authentication.
    /// </summary>
    public string Username { get; private set; } = default!;

    /// <summary>
    /// Gets the user's email address.
    /// </summary>
    public string Email { get; private set; } = default!;

    /// <summary>
    /// Gets the user's full name.
    /// </summary>
    public string FullName { get; private set; } = default!;

    /// <summary>
    /// Gets the user's phone number.
    /// </summary>
    public string? PhoneNumber { get; private set; }

    /// <summary>
    /// Gets the user's department or organizational unit.
    /// </summary>
    public string? Department { get; private set; }

    /// <summary>
    /// Gets the user's job title.
    /// </summary>
    public string? JobTitle { get; private set; }

    /// <summary>
    /// Gets the user's employee ID.
    /// </summary>
    public string? EmployeeId { get; private set; }

    /// <summary>
    /// Gets whether the user account is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets whether the user account is locked.
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets when the user account was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets when the user account was last modified.
    /// </summary>
    public DateTime? LastModifiedAt { get; private set; }

    /// <summary>
    /// Gets when the user last logged in.
    /// </summary>
    public DateTime? LastLoginAt { get; private set; }

    /// <summary>
    /// Gets the number of failed login attempts.
    /// </summary>
    public int FailedLoginAttempts { get; private set; }

    /// <summary>
    /// Gets when the user account expires.
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// Gets the user's roles.
    /// </summary>
    public IReadOnlyCollection<UserRoleAssignment> Roles => _roles.AsReadOnly();

    /// <summary>
    /// Gets the user's active sessions.
    /// </summary>
    public IReadOnlyCollection<UserSession> Sessions => _sessions.AsReadOnly();

    /// <summary>
    /// Gets the user's audit logs.
    /// </summary>
    public IReadOnlyCollection<UserAuditLog> AuditLogs => _auditLogs.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="User"/> class.
    /// </summary>
    /// <param name="username">The unique username.</param>
    /// <param name="email">The user's email address.</param>
    /// <param name="fullName">The user's full name.</param>
    /// <param name="createdBy">Who created this user.</param>
    public User(string username, string email, string fullName, string createdBy)
    {
        SetUsername(username);
        SetEmail(email);
        SetFullName(fullName);
        
        IsActive = true;
        IsLocked = false;
        CreatedAt = DateTime.UtcNow;
        FailedLoginAttempts = 0;

        // Add default user role
        AddRole(UserRole.User.Role, UserRole.User.Description, createdBy);
        
        // Log creation
        AddAuditLog("User account created", "Account", "Create", createdBy);
        
        // Raise domain event
        var @event = new UserCreatedEvent(Id, Username, Email, FullName, createdBy);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected User() { }

    // --- BEHAVIORS ---

    /// <summary>
    /// Sets the username with validation.
    /// </summary>
    /// <param name="username">The new username.</param>
    /// <exception cref="InvalidUsernameException">Thrown when username is invalid.</exception>
    public void SetUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw InvalidUsernameException.Empty(username);
            
        if (username.Length < 3)
            throw InvalidUsernameException.TooShort(username, 3);
            
        if (username.Length > 50)
            throw InvalidUsernameException.TooLong(username, 50);
            
        if (!username.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'))
            throw InvalidUsernameException.InvalidCharacters(username);

        Username = username.Trim().ToLowerInvariant();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the email address with validation.
    /// </summary>
    /// <param name="email">The new email address.</param>
    /// <exception cref="InvalidEmailException">Thrown when email is invalid.</exception>
    public void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidEmailException("Email cannot be empty.", email, "Email must not be empty");
            
        if (email.Length > 255)
            throw new InvalidEmailException("Email is too long.", email, "Email is too long");
            
        if (!IsValidEmail(email))
            throw new InvalidEmailException("Email format is invalid.", email, "Email format is invalid");

        Email = email.Trim().ToLowerInvariant();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the user's full name.
    /// </summary>
    /// <param name="fullName">The new full name.</param>
    /// <exception cref="InvalidFullNameException">Thrown when name is invalid.</exception>
    public void SetFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new InvalidFullNameException("Full name cannot be empty.", fullName, "Full name must not be empty");
            
        if (fullName.Length > 100)
            throw new InvalidFullNameException("Full name is too long.", fullName, "Full name is too long");

        FullName = fullName.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the user's phone number.
    /// </summary>
    /// <param name="phoneNumber">The new phone number.</param>
    public void SetPhoneNumber(string? phoneNumber)
    {
        if (!string.IsNullOrWhiteSpace(phoneNumber) && phoneNumber.Length > 20)
            throw new InvalidPhoneNumberException("Phone number is too long.", phoneNumber, "Phone number is too long");

        PhoneNumber = phoneNumber?.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the user's department.
    /// </summary>
    /// <param name="department">The new department.</param>
    public void SetDepartment(string? department)
    {
        if (!string.IsNullOrWhiteSpace(department) && department.Length > 100)
            throw new InvalidDepartmentException("Department name is too long.", department, "Department name is too long");

        Department = department?.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the user's job title.
    /// </summary>
    /// <param name="jobTitle">The new job title.</param>
    public void SetJobTitle(string? jobTitle)
    {
        if (!string.IsNullOrWhiteSpace(jobTitle) && jobTitle.Length > 100)
            throw new InvalidJobTitleException("Job title is too long.", jobTitle, "Job title is too long");

        JobTitle = jobTitle?.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the user's employee ID.
    /// </summary>
    /// <param name="employeeId">The new employee ID.</param>
    public void SetEmployeeId(string? employeeId)
    {
        if (!string.IsNullOrWhiteSpace(employeeId) && employeeId.Length > 50)
            throw new InvalidEmployeeIdException("Employee ID is too long.", employeeId, "Employee ID is too long");

        EmployeeId = employeeId?.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates the user account.
    /// </summary>
    /// <param name="activatedBy">Who activated the account.</param>
    public void Activate(string activatedBy)
    {
        if (IsActive) return; // Idempotent

        IsActive = true;
        LastModifiedAt = DateTime.UtcNow;
        
        AddAuditLog("User account activated", "Account", "Activate", activatedBy);
        
        var @event = new UserActivatedEvent(Id, Username, activatedBy);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Deactivates the user account.
    /// </summary>
    /// <param name="deactivatedBy">Who deactivated the account.</param>
    /// <param name="reason">Reason for deactivation.</param>
    public void Deactivate(string deactivatedBy, string? reason = null)
    {
        if (!IsActive) return; // Idempotent

        IsActive = false;
        LastModifiedAt = DateTime.UtcNow;
        
        // Terminate all active sessions
        TerminateAllSessions("Account deactivated");
        
        var logMessage = string.IsNullOrEmpty(reason) 
            ? "User account deactivated" 
            : $"User account deactivated: {reason}";
        AddAuditLog(logMessage, "Account", "Deactivate", deactivatedBy);
        
        var @event = new UserDeactivatedEvent(Id, Username, reason, deactivatedBy);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Locks the user account.
    /// </summary>
    /// <param name="lockedBy">Who locked the account.</param>
    /// <param name="reason">Reason for locking.</param>
    public void Lock(string lockedBy, string? reason = null)
    {
        if (IsLocked) return; // Idempotent

        IsLocked = true;
        LastModifiedAt = DateTime.UtcNow;
        
        // Terminate all active sessions
        TerminateAllSessions("Account locked");
        
        var logMessage = string.IsNullOrEmpty(reason) 
            ? "User account locked" 
            : $"User account locked: {reason}";
        AddAuditLog(logMessage, "Account", "Lock", lockedBy);
        
        var @event = new UserLockedEvent(Id, Username, reason, lockedBy);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Unlocks the user account.
    /// </summary>
    /// <param name="unlockedBy">Who unlocked the account.</param>
    public void Unlock(string unlockedBy)
    {
        if (!IsLocked) return; // Idempotent

        IsLocked = false;
        FailedLoginAttempts = 0; // Reset failed attempts
        LastModifiedAt = DateTime.UtcNow;
        
        AddAuditLog("User account unlocked", "Account", "Unlock", unlockedBy);
        
        var @event = new UserUnlockedEvent(Id, Username, unlockedBy);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Records a successful login.
    /// </summary>
    /// <param name="ipAddress">IP address of the login.</param>
    /// <param name="userAgent">User agent string.</param>
    public void RecordSuccessfulLogin(string ipAddress, string? userAgent = null)
    {
        if (!IsActive || IsLocked)
            throw new UserAccountException("Cannot login to inactive or locked account.", Username, "Login", "Account is inactive or locked");

        LastLoginAt = DateTime.UtcNow;
        FailedLoginAttempts = 0; // Reset failed attempts
        
        // Create new session
        var session = new UserSession(this, ipAddress, userAgent);
        _sessions.Add(session);
        
        AddAuditLog("User logged in successfully", "Authentication", "Login", Username, ipAddress);
        
        var @event = new UserLoggedInEvent(Id, Username, ipAddress, userAgent);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Records a failed login attempt.
    /// </summary>
    /// <param name="ipAddress">IP address of the failed attempt.</param>
    /// <param name="reason">Reason for failure.</param>
    public void RecordFailedLogin(string ipAddress, string reason)
    {
        FailedLoginAttempts++;
        LastModifiedAt = DateTime.UtcNow;
        
        AddAuditLog($"Failed login attempt: {reason}", "Authentication", "LoginFailed", Username, ipAddress);
        
        // Auto-lock account after 5 failed attempts
        if (FailedLoginAttempts >= 5 && !IsLocked)
        {
            Lock("System", "Too many failed login attempts");
        }
        
        var @event = new UserLoginFailedEvent(Id, Username, reason, ipAddress, FailedLoginAttempts);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Logs out the user from a specific session.
    /// </summary>
    /// <param name="sessionId">The session ID to terminate.</param>
    /// <param name="reason">Reason for logout.</param>
    public void Logout(Guid sessionId, string? reason = null)
    {
        var session = _sessions.FirstOrDefault(s => s.Id == sessionId);
        if (session != null)
        {
            session.Terminate(reason ?? "User logout");
            AddAuditLog("User logged out", "Authentication", "Logout", Username);
            
            var @event = new UserLoggedOutEvent(Id, Username, sessionId, reason);
            AddDomainEvent(@event);
        }
    }

    /// <summary>
    /// Adds a role to the user.
    /// </summary>
    /// <param name="roleName">The role name.</param>
    /// <param name="roleDescription">The role description.</param>
    /// <param name="assignedBy">Who assigned the role.</param>
    public void AddRole(string roleName, string roleDescription, string assignedBy)
    {
        if (_roles.Any(r => r.Role == roleName))
            return; // Already has this role

        var roleAssignment = new UserRoleAssignment(this, roleName, assignedBy, roleDescription);
        _roles.Add(roleAssignment);
        LastModifiedAt = DateTime.UtcNow;
        
        AddAuditLog($"Role '{roleName}' assigned", "Roles", "Assign", assignedBy);
        
        var @event = new UserRoleAssignedEvent(Id, Username, roleName, assignedBy);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Removes a role from the user.
    /// </summary>
    /// <param name="roleName">The role name to remove.</param>
    /// <param name="removedBy">Who removed the role.</param>
    public void RemoveRole(string roleName, string removedBy)
    {
        var role = _roles.FirstOrDefault(r => r.Role == roleName);
        if (role != null)
        {
            _roles.Remove(role);
            LastModifiedAt = DateTime.UtcNow;
            
            AddAuditLog($"Role '{roleName}' removed", "Roles", "Remove", removedBy);
            
            var @event = new UserRoleRemovedEvent(Id, Username, roleName, removedBy);
            AddDomainEvent(@event);
        }
    }

    /// <summary>
    /// Checks if the user has a specific role.
    /// </summary>
    /// <param name="roleName">The role name to check.</param>
    /// <returns>True if the user has the role.</returns>
    public bool HasRole(string roleName)
    {
        return _roles.Any(r => r.Role == roleName);
    }

    /// <summary>
    /// Checks if the user has any of the specified roles.
    /// </summary>
    /// <param name="roleNames">The role names to check.</param>
    /// <returns>True if the user has any of the roles.</returns>
    public bool HasAnyRole(params string[] roleNames)
    {
        return _roles.Any(r => roleNames.Contains(r.Role));
    }

    /// <summary>
    /// Checks if the user has all of the specified roles.
    /// </summary>
    /// <param name="roleNames">The role names to check.</param>
    /// <returns>True if the user has all of the roles.</returns>
    public bool HasAllRoles(params string[] roleNames)
    {
        return roleNames.All(roleName => _roles.Any(r => r.Role == roleName));
    }

    /// <summary>
    /// Sets the account expiration date.
    /// </summary>
    /// <param name="expiresAt">When the account expires.</param>
    /// <param name="setBy">Who set the expiration.</param>
    public void SetExpiration(DateTime? expiresAt, string setBy)
    {
        if (expiresAt.HasValue && expiresAt.Value <= DateTime.UtcNow)
            throw new InvalidExpirationDateException("Expiration date must be in the future.", expiresAt, "Expiration date must be in the future");

        ExpiresAt = expiresAt;
        LastModifiedAt = DateTime.UtcNow;
        
        var logMessage = expiresAt.HasValue 
            ? $"Account expiration set to {expiresAt.Value:yyyy-MM-dd}" 
            : "Account expiration removed";
        AddAuditLog(logMessage, "Account", "SetExpiration", setBy);
    }

    /// <summary>
    /// Checks if the user account has expired.
    /// </summary>
    /// <returns>True if the account has expired.</returns>
    public bool IsExpired()
    {
        return ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
    }

    /// <summary>
    /// Checks if the user can perform actions.
    /// </summary>
    /// <returns>True if the user can perform actions.</returns>
    public bool CanPerformActions()
    {
        return IsActive && !IsLocked && !IsExpired();
    }

    /// <summary>
    /// Gets active sessions count.
    /// </summary>
    /// <returns>Number of active sessions.</returns>
    public int GetActiveSessionsCount()
    {
        return _sessions.Count(s => s.IsActive);
    }

    /// <summary>
    /// Terminates all active sessions.
    /// </summary>
    /// <param name="reason">Reason for termination.</param>
    public void TerminateAllSessions(string reason)
    {
        foreach (var session in _sessions.Where(s => s.IsActive))
        {
            session.Terminate(reason);
        }
    }

    /// <summary>
    /// Adds an audit log entry.
    /// </summary>
    /// <param name="message">The audit message.</param>
    /// <param name="category">The audit category.</param>
    /// <param name="action">The action performed.</param>
    /// <param name="performedBy">Who performed the action.</param>
    /// <param name="details">Additional details.</param>
    private void AddAuditLog(string message, string category, string action, string performedBy, string? details = null)
    {
        var log = new UserAuditLog(this, message, category, action, performedBy, details);
        _auditLogs.Add(log);
    }

    /// <summary>
    /// Validates email format.
    /// </summary>
    /// <param name="email">Email to validate.</param>
    /// <returns>True if email format is valid.</returns>
    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}