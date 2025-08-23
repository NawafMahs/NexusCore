using FluentAssertions;
using NexusCore.Domain.Companies.Entities;
using Xunit;

namespace NexusCore.Tests.Entities;

/// <summary>
/// Unit tests for the Company entity.
/// Tests cover factory methods, update methods, validation, and business rules.
/// </summary>
public class CompanyTests
{
    #region Create Factory Method Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateCompanySuccessfully()
    {
        // Arrange
        var name = "ACME Corporation";
        var address = "123 Main Street, Business District";
        var phoneNumber = "+1234567890";
        var email = "info@acme.com";

        // Act
        var company = Company.Create(name, address, phoneNumber, email);

        // Assert
        company.Should().NotBeNull();
        company.Name.Should().Be(name);
        company.Address.Should().Be(address);
        company.PhoneNumber.Should().Be(phoneNumber);
        company.Email.Should().Be(email);
        company.IsActive.Should().BeTrue();
        company.Id.Should().NotBeEmpty();
        company.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        company.Branches.Should().BeEmpty();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "";
        var address = "123 Main Street";
        var phoneNumber = "+1234567890";
        var email = "info@acme.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Company.Create(name, address, phoneNumber, email));
        
        exception.Message.Should().Contain("Company name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithWhitespaceOnlyName_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "   ";
        var address = "123 Main Street";
        var phoneNumber = "+1234567890";
        var email = "info@acme.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Company.Create(name, address, phoneNumber, email));
        
        exception.Message.Should().Contain("Company name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithNullName_ShouldThrowArgumentException()
    {
        // Arrange
        string name = null!;
        var address = "123 Main Street";
        var phoneNumber = "+1234567890";
        var email = "info@acme.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Company.Create(name, address, phoneNumber, email));
        
        exception.Message.Should().Contain("Company name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithNameExceeding100Characters_ShouldThrowArgumentException()
    {
        // Arrange
        var name = new string('A', 101); // 101 characters
        var address = "123 Main Street";
        var phoneNumber = "+1234567890";
        var email = "info@acme.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Company.Create(name, address, phoneNumber, email));
        
        exception.Message.Should().Contain("Company name cannot exceed 100 characters");
        exception.ParamName.Should().Be("name");
    }

    [Theory]
    [InlineData("123")]
    [InlineData("abc123")]
    [InlineData("+123456")]
    [InlineData("1234567890123456")] // 16 digits - too long
    public void Create_WithInvalidPhoneNumber_ShouldThrowArgumentException(string invalidPhone)
    {
        // Arrange
        var name = "ACME Corporation";
        var address = "123 Main Street";
        var email = "info@acme.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Company.Create(name, address, invalidPhone, email));
        
        exception.Message.Should().Contain("Phone number must be valid and contain 7 to 15 digits");
        exception.ParamName.Should().Be("phoneNumber");
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@domain.com")]
    [InlineData("user@")]
    [InlineData("user@domain")]
    [InlineData("user@example.com")] // Forbidden domain
    public void Create_WithInvalidEmail_ShouldThrowArgumentException(string invalidEmail)
    {
        // Arrange
        var name = "ACME Corporation";
        var address = "123 Main Street";
        var phoneNumber = "+1234567890";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Company.Create(name, address, phoneNumber, invalidEmail));
        
        exception.ParamName.Should().Be("email");
    }

    [Theory]
    [InlineData("+1234567")]
    [InlineData("+123456789012345")]
    [InlineData("1234567890")]
    public void Create_WithValidPhoneNumber_ShouldCreateCompanySuccessfully(string validPhone)
    {
        // Arrange
        var name = "ACME Corporation";
        var address = "123 Main Street";
        var email = "info@acme.com";

        // Act
        var company = Company.Create(name, address, validPhone, email);

        // Assert
        company.Should().NotBeNull();
        company.PhoneNumber.Should().Be(validPhone);
    }

    [Theory]
    [InlineData("user@domain.com")]
    [InlineData("test.email@company.org")]
    [InlineData("admin@business.net")]
    public void Create_WithValidEmail_ShouldCreateCompanySuccessfully(string validEmail)
    {
        // Arrange
        var name = "ACME Corporation";
        var address = "123 Main Street";
        var phoneNumber = "+1234567890";

        // Act
        var company = Company.Create(name, address, phoneNumber, validEmail);

        // Assert
        company.Should().NotBeNull();
        company.Email.Should().Be(validEmail);
    }

    [Fact]
    public void Create_WithEmptyOptionalFields_ShouldCreateCompanySuccessfully()
    {
        // Arrange
        var name = "ACME Corporation";
        var address = "";
        var phoneNumber = "";
        var email = "";

        // Act
        var company = Company.Create(name, address, phoneNumber, email);

        // Assert
        company.Should().NotBeNull();
        company.Name.Should().Be(name);
        company.Address.Should().Be("");
        company.PhoneNumber.Should().Be("");
        company.Email.Should().Be("");
    }

    [Fact]
    public void Create_WithNullOptionalFields_ShouldCreateCompanySuccessfully()
    {
        // Arrange
        var name = "ACME Corporation";
        string? address = null;
        string? phoneNumber = null;
        string? email = null;

        // Act
        var company = Company.Create(name, address, phoneNumber, email);

        // Assert
        company.Should().NotBeNull();
        company.Name.Should().Be(name);
        company.Address.Should().Be("");
        company.PhoneNumber.Should().Be("");
        company.Email.Should().Be("");
    }

    #endregion

    #region Update Methods Tests

    [Fact]
    public void SetName_WithValidName_ShouldUpdateNameSuccessfully()
    {
        // Arrange
        var company = CreateValidCompany();
        var newName = "Updated Corporation Name";

        // Act
        company.SetName(newName);

        // Assert
        company.Name.Should().Be(newName);
    }

    [Fact]
    public void SetName_WithNameContainingWhitespace_ShouldTrimAndUpdate()
    {
        // Arrange
        var company = CreateValidCompany();
        var newName = "  Updated Corporation Name  ";

        // Act
        company.SetName(newName);

        // Assert
        company.Name.Should().Be("Updated Corporation Name");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetName_WithInvalidName_ShouldThrowArgumentException(string invalidName)
    {
        // Arrange
        var company = CreateValidCompany();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => company.SetName(invalidName));
        exception.Message.Should().Contain("Company name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void SetName_WithNullName_ShouldThrowArgumentException()
    {
        // Arrange
        var company = CreateValidCompany();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => company.SetName(null!));
        exception.Message.Should().Contain("Company name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void SetName_WithNameExceeding100Characters_ShouldThrowArgumentException()
    {
        // Arrange
        var company = CreateValidCompany();
        var longName = new string('A', 101);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => company.SetName(longName));
        exception.Message.Should().Contain("Company name cannot exceed 100 characters");
        exception.ParamName.Should().Be("name");
    }

    #endregion

    #region Activation Tests

    [Fact]
    public void Activate_WhenCalled_ShouldSetIsActiveToTrue()
    {
        // Arrange
        var company = CreateValidCompany();
        company.Deactivate(); // First deactivate

        // Act
        company.Activate();

        // Assert
        company.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Deactivate_WhenCalled_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var company = CreateValidCompany();

        // Act
        company.Deactivate();

        // Assert
        company.IsActive.Should().BeFalse();
    }

    [Fact]
    public void SetAddress_WithValidAddress_ShouldUpdateAddressSuccessfully()
    {
        // Arrange
        var company = CreateValidCompany();
        var newAddress = "456 New Business Avenue";

        // Act
        company.SetAddress(newAddress);

        // Assert
        company.Address.Should().Be(newAddress);
    }

    [Fact]
    public void SetAddress_WithAddressContainingWhitespace_ShouldTrimAndUpdate()
    {
        // Arrange
        var company = CreateValidCompany();
        var newAddress = "  456 New Business Avenue  ";

        // Act
        company.SetAddress(newAddress);

        // Assert
        company.Address.Should().Be("456 New Business Avenue");
    }

    [Fact]
    public void SetAddress_WithNullAddress_ShouldSetToEmptyString()
    {
        // Arrange
        var company = CreateValidCompany();

        // Act
        company.SetAddress(null);

        // Assert
        company.Address.Should().Be("");
    }

    [Fact]
    public void SetPhoneNumber_WithValidPhoneNumber_ShouldUpdatePhoneNumberSuccessfully()
    {
        // Arrange
        var company = CreateValidCompany();
        var newPhoneNumber = "+9876543210";

        // Act
        company.SetPhoneNumber(newPhoneNumber);

        // Assert
        company.PhoneNumber.Should().Be(newPhoneNumber);
    }

    [Fact]
    public void SetPhoneNumber_WithPhoneNumberContainingWhitespace_ShouldThrowArgumentException()
    {
        // Arrange
        var company = CreateValidCompany();
        var newPhoneNumber = "  +9876543210  "; // Contains spaces, will fail validation

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => company.SetPhoneNumber(newPhoneNumber));
        exception.Message.Should().Contain("Phone number must be valid and contain 7 to 15 digits");
        exception.ParamName.Should().Be("phoneNumber");
    }

    [Theory]
    [InlineData("123")]
    [InlineData("abc123")]
    [InlineData("+123456")]
    [InlineData("1234567890123456")] // 16 digits - too long
    public void SetPhoneNumber_WithInvalidPhoneNumber_ShouldThrowArgumentException(string invalidPhone)
    {
        // Arrange
        var company = CreateValidCompany();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => company.SetPhoneNumber(invalidPhone));
        exception.Message.Should().Contain("Phone number must be valid and contain 7 to 15 digits");
        exception.ParamName.Should().Be("phoneNumber");
    }

    [Fact]
    public void SetPhoneNumber_WithNullPhoneNumber_ShouldSetToEmptyString()
    {
        // Arrange
        var company = CreateValidCompany();

        // Act
        company.SetPhoneNumber(null);

        // Assert
        company.PhoneNumber.Should().Be("");
    }

    [Fact]
    public void SetEmail_WithValidEmail_ShouldUpdateEmailSuccessfully()
    {
        // Arrange
        var company = CreateValidCompany();
        var newEmail = "newemail@company.com";

        // Act
        company.SetEmail(newEmail);

        // Assert
        company.Email.Should().Be(newEmail);
    }

    [Fact]
    public void SetEmail_WithEmailContainingWhitespace_ShouldThrowArgumentException()
    {
        // Arrange
        var company = CreateValidCompany();
        var newEmail = "  newemail@company.com  "; // Contains spaces, will fail validation

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => company.SetEmail(newEmail));
        exception.Message.Should().Contain("Email must be a valid email address");
        exception.ParamName.Should().Be("email");
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@domain.com")]
    [InlineData("user@")]
    [InlineData("user@domain")]
    [InlineData("user@example.com")] // Forbidden domain
    public void SetEmail_WithInvalidEmail_ShouldThrowArgumentException(string invalidEmail)
    {
        // Arrange
        var company = CreateValidCompany();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => company.SetEmail(invalidEmail));
        exception.ParamName.Should().Be("email");
    }

    [Fact]
    public void SetEmail_WithNullEmail_ShouldSetToEmptyString()
    {
        // Arrange
        var company = CreateValidCompany();

        // Act
        company.SetEmail(null);

        // Assert
        company.Email.Should().Be("");
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Creates a valid company instance for testing.
    /// </summary>
    private static Company CreateValidCompany()
    {
        return Company.Create(
            "Test Company",
            "123 Test Street",
            "+1234567890",
            "test@company.com"
        );
    }

    #endregion
}
