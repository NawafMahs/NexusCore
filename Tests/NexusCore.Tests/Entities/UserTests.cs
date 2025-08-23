using FluentAssertions;
using NexusCore.Domain.Users;
using NexusCore.Domain.Users.Exceptions;
using Xunit;

namespace NexusCore.Tests.Entities;

/// <summary>
/// Unit tests for the User entity.
/// Tests cover constructor, validation methods, authentication, roles, sessions, audit logging, and business rules.
/// </summary>
public class UserTests
{
    #region Constructor Tests

    [Fact]
    public void Constructor_WithValidData_ShouldCreateUserSuccessfully()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var fullName = "Test User";
        var createdBy = "admin";

        // Act
        var user = new User(username, email, fullName, createdBy);

        // Assert
        user.Should().NotBeNull();
        user.Username.Should().Be(username);
        user.Email.Should().Be(email.ToLowerInvariant());
        user.FullName.Should().Be(fullName);
        user.IsActive.Should().BeTrue();
        user.IsLocked.Should().BeFalse();
        user.Id.Should().NotBeEmpty();
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        user.FailedLoginAttempts.Should().Be(0);
        user.Roles.Should().HaveCount(1); // Default user role
        user.Sessions.Should().BeEmpty();
        user.AuditLogs.Should().HaveCount(1); // Creation audit log
    }

    [Fact]
    public void Constructor_WithValidData_ShouldAddDefaultUserRole()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var fullName = "Test User";
        var createdBy = "admin";

        // Act
        var user = new User(username, email, fullName, createdBy);

        // Assert
        user.Roles.Should().HaveCount(1);
        user.HasRole("User").Should().BeTrue();
    }

    [Fact]
    public void Constructor_WithValidData_ShouldCreateAuditLog()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var fullName = "Test User";
        var createdBy = "admin";

        // Act
        var user = new User(username, email, fullName, createdBy);

        // Assert
        user.AuditLogs.Should().HaveCount(1);
        var auditLog = user.AuditLogs.First();
        auditLog.Action.Should().Be("User account created");
        auditLog.Category.Should().Be("Account");
        auditLog.Action.Should().Be("Create");
        auditLog.PerformedBy.Should().Be(createdBy);
    }

    #endregion

    #region SetUsername Tests

    [Fact]
    public void SetUsername_WithValidUsername_ShouldUpdateUsernameSuccessfully()
    {
        // Arrange
        var user = CreateValidUser();
        var newUsername = "newusername";

        // Act
        user.SetUsername(newUsername);

        // Assert
        user.Username.Should().Be(newUsername);
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetUsername_WithUsernameContainingUppercase_ShouldConvertToLowercase()
    {
        // Arrange
        var user = CreateValidUser();
        var newUsername = "NewUserName";

        // Act
        user.SetUsername(newUsername);

        // Assert
        user.Username.Should().Be("newusername");
    }

    [Fact]
    public void SetUsername_WithUsernameContainingWhitespace_ShouldTrimAndConvert()
    {
        // Arrange
        var user = CreateValidUser();
        var newUsername = "  NewUserName  ";

        // Act
        user.SetUsername(newUsername);

        // Assert
        user.Username.Should().Be("newusername");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SetUsername_WithInvalidUsername_ShouldThrowInvalidUsernameException(string invalidUsername)
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        var exception = Assert.Throws<InvalidUsernameException>(() => user.SetUsername(invalidUsername!));
        exception.Should().NotBeNull();
    }

    [Fact]
    public void SetUsername_WithUsernameTooShort_ShouldThrowInvalidUsernameException()
    {
        // Arrange
        var user = CreateValidUser();
        var shortUsername = "ab"; // 2 characters, minimum is 3

        // Act & Assert
        var exception = Assert.Throws<InvalidUsernameException>(() => user.SetUsername(shortUsername));
        exception.Should().NotBeNull();
    }

    [Fact]
    public void SetUsername_WithUsernameTooLong_ShouldThrowInvalidUsernameException()
    {
        // Arrange
        var user = CreateValidUser();
        var longUsername = new string('a', 51); // 51 characters, maximum is 50

        // Act & Assert
        var exception = Assert.Throws<InvalidUsernameException>(() => user.SetUsername(longUsername));
        exception.Should().NotBeNull();
    }

    [Theory]
    [InlineData("user@name")]
    [InlineData("user name")]
    [InlineData("user#name")]
    [InlineData("user$name")]
    public void SetUsername_WithInvalidCharacters_ShouldThrowInvalidUsernameException(string invalidUsername)
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        var exception = Assert.Throws<InvalidUsernameException>(() => user.SetUsername(invalidUsername));
        exception.Should().NotBeNull();
    }

    [Theory]
    [InlineData("user_name")]
    [InlineData("user-name")]
    [InlineData("username123")]
    [InlineData("123username")]
    public void SetUsername_WithValidCharacters_ShouldUpdateSuccessfully(string validUsername)
    {
        // Arrange
        var user = CreateValidUser();

        // Act
        user.SetUsername(validUsername);

        // Assert
        user.Username.Should().Be(validUsername.ToLowerInvariant());
    }

    #endregion

    #region SetEmail Tests

    [Fact]
    public void SetEmail_WithValidEmail_ShouldUpdateEmailSuccessfully()
    {
        // Arrange
        var user = CreateValidUser();
        var newEmail = "newemail@example.com";

        // Act
        user.SetEmail(newEmail);

        // Assert
        user.Email.Should().Be(newEmail.ToLowerInvariant());
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetEmail_WithEmailContainingUppercase_ShouldConvertToLowercase()
    {
        // Arrange
        var user = CreateValidUser();
        var newEmail = "NewEmail@Example.Com";

        // Act
        user.SetEmail(newEmail);

        // Assert
        user.Email.Should().Be("newemail@example.com");
    }

    [Fact]
    public void SetEmail_WithEmailContainingWhitespace_ShouldTrimAndConvert()
    {
        // Arrange
        var user = CreateValidUser();
        var newEmail = "  NewEmail@Example.Com  ";

        // Act
        user.SetEmail(newEmail);

        // Assert
        user.Email.Should().Be("newemail@example.com");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SetEmail_WithInvalidEmail_ShouldThrowInvalidEmailException(string invalidEmail)
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        var exception = Assert.Throws<InvalidEmailException>(() => user.SetEmail(invalidEmail!));
        exception.Should().NotBeNull();
    }

    [Fact]
    public void SetEmail_WithEmailTooLong_ShouldThrowInvalidEmailException()
    {
        // Arrange
        var user = CreateValidUser();
        var longEmail = new string('a', 250) + "@example.com"; // Over 255 characters

        // Act & Assert
        var exception = Assert.Throws<InvalidEmailException>(() => user.SetEmail(longEmail));
        exception.Should().NotBeNull();
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    [InlineData("user@domain")]
    public void SetEmail_WithInvalidEmailFormat_ShouldThrowInvalidEmailException(string invalidEmail)
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        var exception = Assert.Throws<InvalidEmailException>(() => user.SetEmail(invalidEmail));
        exception.Should().NotBeNull();
    }

    #endregion

    #region SetFullName Tests

    [Fact]
    public void SetFullName_WithValidName_ShouldUpdateNameSuccessfully()
    {
        // Arrange
        var user = CreateValidUser();
        var newName = "New Full Name";

        // Act
        user.SetFullName(newName);

        // Assert
        user.FullName.Should().Be(newName);
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetFullName_WithNameContainingWhitespace_ShouldTrimName()
    {
        // Arrange
        var user = CreateValidUser();
        var newName = "  New Full Name  ";

        // Act
        user.SetFullName(newName);

        // Assert
        user.FullName.Should().Be("New Full Name");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SetFullName_WithInvalidName_ShouldThrowInvalidFullNameException(string invalidName)
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        var exception = Assert.Throws<InvalidFullNameException>(() => user.SetFullName(invalidName!));
        exception.Should().NotBeNull();
    }

    [Fact]
    public void SetFullName_WithNameTooLong_ShouldThrowInvalidFullNameException()
    {
        // Arrange
        var user = CreateValidUser();
        var longName = new string('a', 101); // 101 characters, maximum is 100

        // Act & Assert
        var exception = Assert.Throws<InvalidFullNameException>(() => user.SetFullName(longName));
        exception.Should().NotBeNull();
    }

    #endregion

    #region Activation/Deactivation Tests

    [Fact]
    public void Activate_WhenUserIsInactive_ShouldActivateUser()
    {
        // Arrange
        var user = CreateValidUser();
        user.Deactivate("admin", "Test deactivation");
        var activatedBy = "admin";

        // Act
        user.Activate(activatedBy);

        // Assert
        user.IsActive.Should().BeTrue();
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Activate_WhenUserIsAlreadyActive_ShouldBeIdempotent()
    {
        // Arrange
        var user = CreateValidUser();
        var activatedBy = "admin";
        var originalModifiedAt = user.LastModifiedAt;

        // Act
        user.Activate(activatedBy);

        // Assert
        user.IsActive.Should().BeTrue();
        user.LastModifiedAt.Should().Be(originalModifiedAt);
    }

    [Fact]
    public void Deactivate_WhenUserIsActive_ShouldDeactivateUser()
    {
        // Arrange
        var user = CreateValidUser();
        var deactivatedBy = "admin";
        var reason = "Test deactivation";

        // Act
        user.Deactivate(deactivatedBy, reason);

        // Assert
        user.IsActive.Should().BeFalse();
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Deactivate_WhenUserIsAlreadyInactive_ShouldBeIdempotent()
    {
        // Arrange
        var user = CreateValidUser();
        user.Deactivate("admin", "First deactivation");
        var originalModifiedAt = user.LastModifiedAt;

        // Act
        user.Deactivate("admin", "Second deactivation");

        // Assert
        user.IsActive.Should().BeFalse();
        user.LastModifiedAt.Should().Be(originalModifiedAt);
    }

    #endregion

    #region Lock/Unlock Tests

    [Fact]
    public void Lock_WhenUserIsUnlocked_ShouldLockUser()
    {
        // Arrange
        var user = CreateValidUser();
        var lockedBy = "admin";
        var reason = "Security violation";

        // Act
        user.Lock(lockedBy, reason);

        // Assert
        user.IsLocked.Should().BeTrue();
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Lock_WhenUserIsAlreadyLocked_ShouldBeIdempotent()
    {
        // Arrange
        var user = CreateValidUser();
        user.Lock("admin", "First lock");
        var originalModifiedAt = user.LastModifiedAt;

        // Act
        user.Lock("admin", "Second lock");

        // Assert
        user.IsLocked.Should().BeTrue();
        user.LastModifiedAt.Should().Be(originalModifiedAt);
    }

    [Fact]
    public void Unlock_WhenUserIsLocked_ShouldUnlockUser()
    {
        // Arrange
        var user = CreateValidUser();
        user.Lock("admin", "Test lock");
        var unlockedBy = "admin";

        // Act
        user.Unlock(unlockedBy);

        // Assert
        user.IsLocked.Should().BeFalse();
        user.FailedLoginAttempts.Should().Be(0); // Should reset failed attempts
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Unlock_WhenUserIsAlreadyUnlocked_ShouldBeIdempotent()
    {
        // Arrange
        var user = CreateValidUser();
        var originalModifiedAt = user.LastModifiedAt;

        // Act
        user.Unlock("admin");

        // Assert
        user.IsLocked.Should().BeFalse();
        user.LastModifiedAt.Should().Be(originalModifiedAt);
    }

    #endregion

    #region Authentication Tests

    [Fact]
    public void RecordSuccessfulLogin_WithActiveUser_ShouldUpdateLoginInfo()
    {
        // Arrange
        var user = CreateValidUser();
        var ipAddress = "192.168.1.100";
        var userAgent = "Chrome/91.0";

        // Act
        user.RecordSuccessfulLogin(ipAddress, userAgent);

        // Assert
        user.LastLoginAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        user.FailedLoginAttempts.Should().Be(0);
        user.Sessions.Should().HaveCount(1);
        user.GetActiveSessionsCount().Should().Be(1);
    }

    [Fact]
    public void RecordSuccessfulLogin_WithInactiveUser_ShouldThrowUserAccountException()
    {
        // Arrange
        var user = CreateValidUser();
        user.Deactivate("admin", "Test");
        var ipAddress = "192.168.1.100";

        // Act & Assert
        var exception = Assert.Throws<UserAccountException>(() =>
            user.RecordSuccessfulLogin(ipAddress));

        exception.Message.Should().Contain("Cannot login to inactive or locked account");
    }

    [Fact]
    public void RecordSuccessfulLogin_WithLockedUser_ShouldThrowUserAccountException()
    {
        // Arrange
        var user = CreateValidUser();
        user.Lock("admin", "Test");
        var ipAddress = "192.168.1.100";

        // Act & Assert
        var exception = Assert.Throws<UserAccountException>(() =>
            user.RecordSuccessfulLogin(ipAddress));

        exception.Message.Should().Contain("Cannot login to inactive or locked account");
    }

    [Fact]
    public void RecordFailedLogin_ShouldIncrementFailedAttempts()
    {
        // Arrange
        var user = CreateValidUser();
        var ipAddress = "192.168.1.100";
        var reason = "Invalid password";

        // Act
        user.RecordFailedLogin(ipAddress, reason);

        // Assert
        user.FailedLoginAttempts.Should().Be(1);
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void RecordFailedLogin_After5Attempts_ShouldLockAccount()
    {
        // Arrange
        var user = CreateValidUser();
        var ipAddress = "192.168.1.100";
        var reason = "Invalid password";

        // Act - Record 5 failed attempts
        for (int i = 0; i < 5; i++)
        {
            user.RecordFailedLogin(ipAddress, reason);
        }

        // Assert
        user.FailedLoginAttempts.Should().Be(5);
        user.IsLocked.Should().BeTrue();
    }

    #endregion

    #region Role Management Tests

    [Fact]
    public void AddRole_WithNewRole_ShouldAddRoleSuccessfully()
    {
        // Arrange
        var user = CreateValidUser();
        var roleName = "Admin";
        var roleDescription = "Administrator role";
        var assignedBy = "system";

        // Act
        user.AddRole(roleName, roleDescription, assignedBy);

        // Assert
        user.Roles.Should().HaveCount(2); // Default User role + new Admin role
        user.HasRole(roleName).Should().BeTrue();
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void AddRole_WithExistingRole_ShouldBeIdempotent()
    {
        // Arrange
        var user = CreateValidUser();
        var roleName = "Admin";
        var roleDescription = "Administrator role";
        var assignedBy = "system";

        user.AddRole(roleName, roleDescription, assignedBy);
        var originalRoleCount = user.Roles.Count;

        // Act
        user.AddRole(roleName, roleDescription, assignedBy);

        // Assert
        user.Roles.Should().HaveCount(originalRoleCount); // Should not add duplicate
        user.HasRole(roleName).Should().BeTrue();
    }

    [Fact]
    public void RemoveRole_WithExistingRole_ShouldRemoveRoleSuccessfully()
    {
        // Arrange
        var user = CreateValidUser();
        var roleName = "Admin";
        var roleDescription = "Administrator role";
        var assignedBy = "system";
        var removedBy = "system";

        user.AddRole(roleName, roleDescription, assignedBy);

        // Act
        user.RemoveRole(roleName, removedBy);

        // Assert
        user.HasRole(roleName).Should().BeFalse();
        user.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void RemoveRole_WithNonExistingRole_ShouldBeIdempotent()
    {
        // Arrange
        var user = CreateValidUser();
        var roleName = "NonExistingRole";
        var removedBy = "system";
        var originalRoleCount = user.Roles.Count;

        // Act
        user.RemoveRole(roleName, removedBy);

        // Assert
        user.Roles.Should().HaveCount(originalRoleCount);
        user.HasRole(roleName).Should().BeFalse();
    }

    [Fact]
    public void HasRole_WithExistingRole_ShouldReturnTrue()
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        user.HasRole("User").Should().BeTrue(); // Default role
    }

    [Fact]
    public void HasRole_WithNonExistingRole_ShouldReturnFalse()
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        user.HasRole("NonExistingRole").Should().BeFalse();
    }

    [Fact]
    public void HasAnyRole_WithMatchingRoles_ShouldReturnTrue()
    {
        // Arrange
        var user = CreateValidUser();
        user.AddRole("Admin", "Administrator", "system");

        // Act & Assert
        user.HasAnyRole(new[] { "Admin", "SuperUser" }).Should().BeTrue();
    }

    [Fact]
    public void HasAnyRole_WithNoMatchingRoles_ShouldReturnFalse()
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        user.HasAnyRole(new[] { "Admin", "SuperUser" }).Should().BeFalse();
    }

    [Fact]
    public void HasAllRoles_WithAllMatchingRoles_ShouldReturnTrue()
    {
        // Arrange
        var user = CreateValidUser();
        user.AddRole("Admin", "Administrator", "system");
        user.AddRole("Operator", "Operator", "system");

        // Act & Assert
        user.HasAllRoles(new[] { "User", "Admin" }).Should().BeTrue();
    }

    [Fact]
    public void HasAllRoles_WithSomeMissingRoles_ShouldReturnFalse()
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        user.HasAllRoles(new[] { "User", "Admin" }).Should().BeFalse();
    }

    #endregion

    #region Business Logic Tests

    [Fact]
    public void CanPerformActions_WithActiveUnlockedUser_ShouldReturnTrue()
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        user.CanPerformActions().Should().BeTrue();
    }

    [Fact]
    public void CanPerformActions_WithInactiveUser_ShouldReturnFalse()
    {
        // Arrange
        var user = CreateValidUser();
        user.Deactivate("admin", "Test");

        // Act & Assert
        user.CanPerformActions().Should().BeFalse();
    }

    [Fact]
    public void CanPerformActions_WithLockedUser_ShouldReturnFalse()
    {
        // Arrange
        var user = CreateValidUser();
        user.Lock("admin", "Test");

        // Act & Assert
        user.CanPerformActions().Should().BeFalse();
    }

    [Fact]
    public void IsExpired_WithNoExpirationDate_ShouldReturnFalse()
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        user.IsExpired().Should().BeFalse();
    }

    [Fact]
    public void IsExpired_WithFutureExpirationDate_ShouldReturnFalse()
    {
        // Arrange
        var user = CreateValidUser();
        user.SetExpiration(DateTime.UtcNow.AddDays(30), "admin");

        // Act & Assert
        user.IsExpired().Should().BeFalse();
    }

    [Fact]
    public void SetExpiration_WithPastDate_ShouldThrowInvalidExpirationDateException()
    {
        // Arrange
        var user = CreateValidUser();
        var pastDate = DateTime.UtcNow.AddDays(-1);

        // Act & Assert
        var exception = Assert.Throws<InvalidExpirationDateException>(() =>
            user.SetExpiration(pastDate, "admin"));

        exception.Should().NotBeNull();
    }

    [Fact]
    public void SetExpiration_WithNullDate_ShouldRemoveExpiration()
    {
        // Arrange
        var user = CreateValidUser();
        user.SetExpiration(DateTime.UtcNow.AddDays(30), "admin");

        // Act
        user.SetExpiration(null, "admin");

        // Assert
        user.ExpiresAt.Should().BeNull();
        user.IsExpired().Should().BeFalse();
    }

    [Fact]
    public void GetActiveSessionsCount_WithNoSessions_ShouldReturnZero()
    {
        // Arrange
        var user = CreateValidUser();

        // Act & Assert
        user.GetActiveSessionsCount().Should().Be(0);
    }

    [Fact]
    public void GetActiveSessionsCount_WithActiveSessions_ShouldReturnCorrectCount()
    {
        // Arrange
        var user = CreateValidUser();
        user.RecordSuccessfulLogin("192.168.1.100", "Chrome");
        user.RecordSuccessfulLogin("192.168.1.101", "Firefox");

        // Act & Assert
        user.GetActiveSessionsCount().Should().Be(2);
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Creates a valid user instance for testing.
    /// </summary>
    private static User CreateValidUser()
    {
        return new User("testuser", "test@example.com", "Test User", "admin");
    }

    #endregion
}
