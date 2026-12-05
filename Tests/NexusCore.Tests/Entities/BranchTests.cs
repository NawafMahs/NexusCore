using FluentAssertions;
using NexusCore.Domain.Companies.Entities;
using Xunit;

namespace NexusCore.Tests.Entities;

/// <summary>
/// Unit tests for the Branch entity.
/// Tests cover factory methods, update methods, validation, business rules, and company relationships.
/// </summary>
public class BranchTests
{
    #region Create Factory Method Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateBranchSuccessfully()
    {
        // Arrange
        var company = CreateValidCompany();
        var name = "Main Branch";
        var address = "123 Branch Street, Business District";
        var phoneNumber = "+1234567890";
        var email = "branch@company.com";

        // Act
        var branch = Branch.Create(name, address, phoneNumber, email, company.Id);

        // Assert
        branch.Should().NotBeNull();
        branch.Name.Should().Be(name);
        branch.Address.Should().Be(address);
        branch.PhoneNumber.Should().Be(phoneNumber);
        branch.Email.Should().Be(email);
        branch.IsActive.Should().BeTrue();
        branch.Id.Should().NotBeEmpty();
        branch.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        branch.Company.Should().Be(company);
        branch.CompanyRef.Should().Be(company.Id);
    }

    [Fact]
    public void Create_WithValidData_ShouldAddBranchToCompany()
    {
        // Arrange
        var company = CreateValidCompany();
        var name = "Main Branch";
        var address = "123 Branch Street";
        var phoneNumber = "+1234567890";
        var email = "branch@company.com";

        // Act
        var branch = Branch.Create(name, address, phoneNumber, email, company.Id);

        // Assert
        company.Branches.Should().Contain(branch);
        company.Branches.Should().HaveCount(1);
    }

    [Fact]
    public void Create_WithNullCompany_ShouldThrowArgumentNullException()
    {
        // Arrange
        Company company = null!;
        var name = "Main Branch";
        var address = "123 Branch Street";
        var phoneNumber = "+1234567890";
        var email = "branch@company.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => 
            Branch.Create(name, address, phoneNumber, email, company.Id));
        
        exception.ParamName.Should().Be("company");
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        // Arrange
        var company = CreateValidCompany();
        var name = "";
        var address = "123 Branch Street";
        var phoneNumber = "+1234567890";
        var email = "branch@company.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Branch.Create(name, address, phoneNumber, email, company.Id));
        
        exception.Message.Should().Contain("Branch name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithWhitespaceOnlyName_ShouldThrowArgumentException()
    {
        // Arrange
        var company = CreateValidCompany();
        var name = "   ";
        var address = "123 Branch Street";
        var phoneNumber = "+1234567890";
        var email = "branch@company.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Branch.Create(name, address, phoneNumber, email, company.Id));
        
        exception.Message.Should().Contain("Branch name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithNullName_ShouldThrowArgumentException()
    {
        // Arrange
        var company = CreateValidCompany();
        string name = null!;
        var address = "123 Branch Street";
        var phoneNumber = "+1234567890";
        var email = "branch@company.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Branch.Create(name, address, phoneNumber, email, company.Id));
        
        exception.Message.Should().Contain("Branch name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithNameExceeding100Characters_ShouldThrowArgumentException()
    {
        // Arrange
        var company = CreateValidCompany();
        var name = new string('A', 101); // 101 characters
        var address = "123 Branch Street";
        var phoneNumber = "+1234567890";
        var email = "branch@company.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Branch.Create(name, address, phoneNumber, email, company.Id));
        
        exception.Message.Should().Contain("Branch name cannot exceed 100 characters");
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
        var company = CreateValidCompany();
        var name = "Main Branch";
        var address = "123 Branch Street";
        var email = "branch@company.com";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Branch.Create(name, address, invalidPhone, email, company.Id));
        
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
        var company = CreateValidCompany();
        var name = "Main Branch";
        var address = "123 Branch Street";
        var phoneNumber = "+1234567890";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Branch.Create(name, address, phoneNumber, invalidEmail, company.Id));
        
        exception.ParamName.Should().Be("email");
    }

    [Fact]
    public void Create_WithEmptyOptionalFields_ShouldCreateBranchSuccessfully()
    {
        // Arrange
        var company = CreateValidCompany();
        var name = "Main Branch";
        var address = "";
        var phoneNumber = "";
        var email = "";

        // Act
        var branch = Branch.Create(name, address, phoneNumber, email, company.Id);

        // Assert
        branch.Should().NotBeNull();
        branch.Name.Should().Be(name);
        branch.Address.Should().Be("");
        branch.PhoneNumber.Should().Be("");
        branch.Email.Should().Be("");
    }

    [Fact]
    public void Create_WithNullOptionalFields_ShouldCreateBranchSuccessfully()
    {
        // Arrange
        var company = CreateValidCompany();
        var name = "Main Branch";
        string? address = null;
        string? phoneNumber = null;
        string? email = null;

        // Act
        var branch = Branch.Create(name, address, phoneNumber, email, company.Id);

        // Assert
        branch.Should().NotBeNull();
        branch.Name.Should().Be(name);
        branch.Address.Should().Be("");
        branch.PhoneNumber.Should().Be("");
        branch.Email.Should().Be("");
    }

    [Fact]
    public void Create_WithInputsContainingWhitespace_ShouldThrowArgumentException()
    {
        // Arrange
        var company = CreateValidCompany();
        var name = "  Main Branch  ";
        var address = "  123 Branch Street  ";
        var phoneNumber = "  +1234567890  "; // Contains spaces, will fail validation
        var email = "  branch@company.com  "; // Contains spaces, will fail validation

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Branch.Create(name, address, phoneNumber, email, company.Id));

        exception.Message.Should().Contain("Phone number must be valid and contain 7 to 15 digits");
        exception.ParamName.Should().Be("phoneNumber");
    }

    [Fact]
    public void Create_WithValidInputsContainingWhitespace_ShouldTrimInputs()
    {
        // Arrange
        var company = CreateValidCompany();
        var name = "  Main Branch  ";
        var address = "  123 Branch Street  ";
        var phoneNumber = "+1234567890"; // Valid phone without spaces
        var email = "branch@company.com"; // Valid email without spaces

        // Act
        var branch = Branch.Create(name, address, phoneNumber, email, company.Id);

        // Assert
        branch.Name.Should().Be("Main Branch");
        branch.Address.Should().Be("123 Branch Street");
        branch.PhoneNumber.Should().Be(phoneNumber);
        branch.Email.Should().Be(email);
    }

    #endregion

    #region Update Methods Tests

    [Fact]
    public void SetName_WithValidName_ShouldUpdateNameSuccessfully()
    {
        // Arrange
        var branch = CreateValidBranch();
        var newName = "Updated Branch Name";

        // Act
        branch.SetName(newName);

        // Assert
        branch.Name.Should().Be(newName);
    }

    [Fact]
    public void SetName_WithNameContainingWhitespace_ShouldTrimAndUpdate()
    {
        // Arrange
        var branch = CreateValidBranch();
        var newName = "  Updated Branch Name  ";

        // Act
        branch.SetName(newName);

        // Assert
        branch.Name.Should().Be("Updated Branch Name");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetName_WithInvalidName_ShouldThrowArgumentException(string invalidName)
    {
        // Arrange
        var branch = CreateValidBranch();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => branch.SetName(invalidName));
        exception.Message.Should().Contain("Branch name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void SetName_WithNullName_ShouldThrowArgumentException()
    {
        // Arrange
        var branch = CreateValidBranch();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => branch.SetName(null!));
        exception.Message.Should().Contain("Branch name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void SetName_WithNameExceeding100Characters_ShouldThrowArgumentException()
    {
        // Arrange
        var branch = CreateValidBranch();
        var longName = new string('A', 101);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => branch.SetName(longName));
        exception.Message.Should().Contain("Branch name cannot exceed 100 characters");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void SetAddress_WithValidAddress_ShouldUpdateAddressSuccessfully()
    {
        // Arrange
        var branch = CreateValidBranch();
        var newAddress = "789 New Branch Avenue";

        // Act
        branch.SetAddress(newAddress);

        // Assert
        branch.Address.Should().Be(newAddress);
    }

    [Fact]
    public void SetAddress_WithAddressContainingWhitespace_ShouldTrimAndUpdate()
    {
        // Arrange
        var branch = CreateValidBranch();
        var newAddress = "  789 New Branch Avenue  ";

        // Act
        branch.SetAddress(newAddress);

        // Assert
        branch.Address.Should().Be("789 New Branch Avenue");
    }

    [Fact]
    public void SetAddress_WithNullAddress_ShouldSetToEmptyString()
    {
        // Arrange
        var branch = CreateValidBranch();

        // Act
        branch.SetAddress(null);

        // Assert
        branch.Address.Should().Be("");
    }

    [Fact]
    public void SetPhoneNumber_WithValidPhoneNumber_ShouldUpdatePhoneNumberSuccessfully()
    {
        // Arrange
        var branch = CreateValidBranch();
        var newPhoneNumber = "+5555555555";

        // Act
        branch.SetPhoneNumber(newPhoneNumber);

        // Assert
        branch.PhoneNumber.Should().Be(newPhoneNumber);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("abc123")]
    [InlineData("+123456")]
    [InlineData("1234567890123456")] // 16 digits - too long
    public void SetPhoneNumber_WithInvalidPhoneNumber_ShouldThrowArgumentException(string invalidPhone)
    {
        // Arrange
        var branch = CreateValidBranch();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => branch.SetPhoneNumber(invalidPhone));
        exception.Message.Should().Contain("Phone number must be valid and contain 7 to 15 digits");
        exception.ParamName.Should().Be("phoneNumber");
    }

    [Fact]
    public void SetPhoneNumber_WithNullPhoneNumber_ShouldSetToEmptyString()
    {
        // Arrange
        var branch = CreateValidBranch();

        // Act
        branch.SetPhoneNumber(null);

        // Assert
        branch.PhoneNumber.Should().Be("");
    }

    [Fact]
    public void SetEmail_WithValidEmail_ShouldUpdateEmailSuccessfully()
    {
        // Arrange
        var branch = CreateValidBranch();
        var newEmail = "newemail@branch.com";

        // Act
        branch.SetEmail(newEmail);

        // Assert
        branch.Email.Should().Be(newEmail);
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
        var branch = CreateValidBranch();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => branch.SetEmail(invalidEmail));
        exception.ParamName.Should().Be("email");
    }

    [Fact]
    public void SetEmail_WithNullEmail_ShouldSetToEmptyString()
    {
        // Arrange
        var branch = CreateValidBranch();

        // Act
        branch.SetEmail(null);

        // Assert
        branch.Email.Should().Be("");
    }

    #endregion

    #region Activation Tests

    [Fact]
    public void Activate_WhenCalled_ShouldSetIsActiveToTrue()
    {
        // Arrange
        var branch = CreateValidBranch();
        branch.Deactivate(); // First deactivate

        // Act
        branch.Activate();

        // Assert
        branch.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Deactivate_WhenCalled_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var branch = CreateValidBranch();

        // Act
        branch.Deactivate();

        // Assert
        branch.IsActive.Should().BeFalse();
    }

    #endregion

    #region Company Relationship Tests

    [Fact]
    public void ChangeCompany_WithValidCompany_ShouldUpdateCompanySuccessfully()
    {
        // Arrange
        var originalCompany = CreateValidCompany();
        var newCompany = Company.Create("New Company", "New Address", "+1111111111", "new@company.com");
        var branch = Branch.Create("Test Branch", "Test Address", "+2222222222", "test@branch.com", originalCompany.Id);

        // Act
        branch.ChangeCompany(newCompany);

        // Assert
        branch.Company.Should().Be(newCompany);
        branch.CompanyRef.Should().Be(newCompany.Id);
        newCompany.Branches.Should().Contain(branch);
        originalCompany.Branches.Should().NotContain(branch);
    }

    [Fact]
    public void ChangeCompany_WithNullCompany_ShouldThrowArgumentNullException()
    {
        // Arrange
        var branch = CreateValidBranch();

        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => branch.ChangeCompany(null!));
        exception.ParamName.Should().Be("newCompany");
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

    /// <summary>
    /// Creates a valid branch instance for testing.
    /// </summary>
    private static Branch CreateValidBranch()
    {
        var company = CreateValidCompany();
        return Branch.Create(
            "Test Branch",
            "456 Branch Street",
            "+9876543210",
            "branch@company.com",
            company.Id
        );
    }

    #endregion
}
