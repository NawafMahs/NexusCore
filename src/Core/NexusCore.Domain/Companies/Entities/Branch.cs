using NexusCore.Core.SharedKernel;
using System.Text.RegularExpressions;

namespace NexusCore.Domain.Companies.Entities;

/// <summary>
/// Represents a branch entity related to a company.
/// </summary>
public class Branch : BaseEntity
{
    /// <summary>
    /// Gets the branch name.
    /// </summary>
    public string Name { get; private set; } = default!;

    /// <summary>
    /// Gets the branch address.
    /// </summary>
    public string Address { get; private set; } = default!;

    /// <summary>
    /// Gets the branch phone number.
    /// </summary>
    public string PhoneNumber { get; private set; } = default!;

    /// <summary>
    /// Gets the branch email.
    /// </summary>
    public string Email { get; private set; } = default!;

    /// <summary>
    /// Indicates whether the branch is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets the date and time when the branch was created (in UTC).
    /// </summary>
    public DateTime CreatedDate { get; private set; }

    /// <summary>
    /// Gets the foreign key reference to the associated company.
    /// </summary>
    public Guid CompanyRef { get; private set; }

    /// <summary>
    /// Gets the company this branch belongs to.
    /// </summary>
    public Company Company { get; private set; } = default!;

    /// <summary>
    /// Initializes a new instance of the <see cref="Branch"/> class with the specified details and associated company.
    /// </summary>
    /// <param name="name">The branch name.</param>
    /// <param name="address">The branch address.</param>
    /// <param name="phoneNumber">The branch phone number.</param>
    /// <param name="email">The branch email.</param>
    /// <param name="company">The associated company.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="company"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is null or whitespace.</exception>
    private Branch(string name, string address, string phoneNumber, string email, Company company)
    {
        SetName(name);
        SetAddress(address);
        SetPhoneNumber(phoneNumber);
        SetEmail(email);

        Company = company ?? throw new ArgumentNullException(nameof(company));
        CompanyRef = company.Id;

        IsActive = true;
        CreatedDate = DateTime.UtcNow;

        company.AddBranch(this);
    }

    /// <summary>
    /// Protected parameterless constructor for ORM (e.g., EF Core) materialization.
    /// </summary>
    protected Branch() { }

    /// <summary>
    /// Creates a new Branch with the specified details and associated company.
    /// </summary>
    /// <param name="name">The branch name.</param>
    /// <param name="address">The branch address.</param>
    /// <param name="phoneNumber">The branch phone number.</param>
    /// <param name="email">The branch email.</param>
    /// <param name="company">The associated company.</param>
    /// <returns>A new Branch instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="company"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when inputs are invalid.</exception>
    public static Branch Create(string name, string address, string phoneNumber, string email, Company company)
    {
        // Validate company
        if (company == null)
            throw new ArgumentNullException(nameof(company));
        
        // Validate and trim other inputs
        ValidateBranchData(name, phoneNumber, email);
        
        // Trim inputs
        name = name.Trim();
        address = address?.Trim() ?? string.Empty;
        phoneNumber = phoneNumber?.Trim() ?? string.Empty;
        email = email?.Trim() ?? string.Empty;
        
        // Create the branch
        return new Branch(name, address, phoneNumber, email, company);
    }

    /// <summary>
    /// Creates a new Branch with the specified details and company ID.
    /// </summary>
    /// <param name="name">The branch name.</param>
    /// <param name="address">The branch address.</param>
    /// <param name="phoneNumber">The branch phone number.</param>
    /// <param name="email">The branch email.</param>
    /// <param name="companyId">The ID of the company to associate with the branch.</param>
    /// <returns>A branch creation request that should be fulfilled by a repository.</returns>
    /// <exception cref="ArgumentException">Thrown when inputs are invalid.</exception>
    public static BranchCreationRequest CreateWithCompanyId(
        string name, 
        string address, 
        string phoneNumber, 
        string email, 
        Guid companyId)
    {
        // Validate company ID
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID must not be empty.", nameof(companyId));
        
        // Validate and trim other inputs
        ValidateBranchData(name, phoneNumber, email);
        
        // Trim inputs
        name = name.Trim();
        address = address?.Trim() ?? string.Empty;
        phoneNumber = phoneNumber?.Trim() ?? string.Empty;
        email = email?.Trim() ?? string.Empty;
        
        return new BranchCreationRequest(name, address, phoneNumber, email, companyId);
    }

    /// <summary>
    /// Validates branch data for creation or updates.
    /// </summary>
    /// <param name="name">Branch name to validate.</param>
    /// <param name="phoneNumber">Phone number to validate.</param>
    /// <param name="email">Email to validate.</param>
    /// <exception cref="ArgumentException">Thrown when any input is invalid.</exception>
    private static void ValidateBranchData(string name, string phoneNumber, string email)
    {
        // Validate name
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Branch name must not be empty.", nameof(name));
        
        if (name.Length > 100)
            throw new ArgumentException("Branch name cannot exceed 100 characters.", nameof(name));
        
        // Validate phone number if provided
        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            var phoneRegex = new Regex(@"^\+?\d{7,15}$");
            if (!phoneRegex.IsMatch(phoneNumber))
                throw new ArgumentException("Phone number must be valid and contain 7 to 15 digits.", nameof(phoneNumber));
        }
        
        // Validate email if provided
        if (!string.IsNullOrWhiteSpace(email))
        {
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(email))
                throw new ArgumentException("Email must be a valid email address.", nameof(email));
            
            if (email.EndsWith("@example.com"))
                throw new ArgumentException("Email domain '@example.com' is not allowed.", nameof(email));
        }
    }

    /// <summary>
    /// Activates the branch.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Deactivates the branch.
    /// </summary>
    public void Deactivate() => IsActive = false;

    /// <summary>
    /// Updates the branch name.
    /// </summary>
    /// <param name="name">The new name.</param> 
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is null or whitespace.</exception>
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Branch name must not be empty.", nameof(name));
        
        if (name.Length > 100)
            throw new ArgumentException("Branch name cannot exceed 100 characters.", nameof(name));

        Name = name.Trim();
    }

    /// <summary>
    /// Updates the branch address.
    /// </summary>
    /// <param name="address">The new address.</param>
    public void SetAddress(string address)
    {
        Address = address?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Updates the branch phone number.
    /// </summary>
    /// <param name="phoneNumber">The new phone number.</param>
    /// <exception cref="ArgumentException">Thrown when phone number is invalid.</exception>
    public void SetPhoneNumber(string phoneNumber)
    {
        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            var phoneRegex = new Regex(@"^\+?\d{7,15}$");
            if (!phoneRegex.IsMatch(phoneNumber))
                throw new ArgumentException("Phone number must be valid and contain 7 to 15 digits.", nameof(phoneNumber));
        }
        
        PhoneNumber = phoneNumber?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Updates the branch email.
    /// </summary>
    /// <param name="email">The new email.</param>
    /// <exception cref="ArgumentException">Thrown when email is invalid.</exception>
    public void SetEmail(string email)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(email))
                throw new ArgumentException("Email must be a valid email address.", nameof(email));
            
            if (email.EndsWith("@example.com"))
                throw new ArgumentException("Email domain '@example.com' is not allowed.", nameof(email));
        }
        
        Email = email?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Changes the company this branch belongs to.
    /// </summary>
    /// <param name="newCompany">The new company.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="newCompany"/> is null.</exception>
    public void ChangeCompany(Company newCompany)
    {
        if (newCompany is null) throw new ArgumentNullException(nameof(newCompany));

        Company?.RemoveBranch(this);

        Company = newCompany;
        CompanyRef = newCompany.Id;

        newCompany.AddBranch(this);
    }

    /// <summary>
    /// Represents a request to create a branch that requires loading a company.
    /// This is used when creating a branch with only a company ID reference.
    /// </summary>
    public class BranchCreationRequest
    {
        /// <summary>
        /// The branch name.
        /// </summary>
        public string Name { get; }
        
        /// <summary>
        /// The branch address.
        /// </summary>
        public string Address { get; }
        
        /// <summary>
        /// The branch phone number.
        /// </summary>
        public string PhoneNumber { get; }
        
        /// <summary>
        /// The branch email.
        /// </summary>
        public string Email { get; }
        
        /// <summary>
        /// The ID of the company to associate with the branch.
        /// </summary>
        public Guid CompanyId { get; }

        /// <summary>
        /// Creates a new branch creation request.
        /// </summary>
        internal BranchCreationRequest(string name, string address, string phoneNumber, string email, Guid companyId)
        {
            Name = name;
            Address = address;
            PhoneNumber = phoneNumber;
            Email = email;
            CompanyId = companyId;
        }

        /// <summary>
        /// Creates a branch using the specified company.
        /// </summary>
        /// <param name="company">The company to associate with the branch.</param>
        /// <returns>A new Branch instance.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="company"/> is null.</exception>
        public Branch WithCompany(Company company)
        {
            return Branch.Create(Name, Address, PhoneNumber, Email, company);
        }
    }
}