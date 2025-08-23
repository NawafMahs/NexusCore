using NexusCore.Core.SharedKernel;
using System.Text.RegularExpressions;

namespace NexusCore.Domain.Companies.Entities;

/// <summary>
/// Represents a company entity with its details and related branches.
/// </summary>
public class Company : BaseEntity
{
    private readonly List<Branch> _branches = new();

    /// <summary>
    /// Gets the company name.
    /// </summary>
    public string Name { get; private set; } = default!;

    /// <summary>
    /// Gets the company address.
    /// </summary>
    public string Address { get; private set; } = default!;

    /// <summary>
    /// Gets the company phone number.
    /// </summary>
    public string PhoneNumber { get; private set; } = default!;

    /// <summary>
    /// Gets the company email.
    /// </summary>
    public string Email { get; private set; } = default!;

    /// <summary>
    /// Indicates whether the company is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets the date and time when the company was created (in UTC).
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the read-only collection of branches associated with the company.
    /// </summary>
    public IReadOnlyCollection<Branch> Branches => _branches.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="Company"/> class with the specified details.
    /// </summary>
    /// <param name="name">The company name.</param>
    /// <param name="address">The company address.</param>
    /// <param name="phoneNumber">The company phone number.</param>
    /// <param name="email">The company email.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is null or whitespace.</exception>
    private Company(string name, string address, string phoneNumber, string email)
    {
        SetName(name);
        SetAddress(address);
        SetPhoneNumber(phoneNumber);
        SetEmail(email);

        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM (e.g., EF Core) materialization.
    /// </summary>
    protected Company() { }

    /// <summary>
    /// Creates a new company with the specified details.
    /// </summary>
    /// <param name="name">The company name.</param>
    /// <param name="address">The company address.</param>
    /// <param name="phoneNumber">The company phone number.</param>
    /// <param name="email">The company email.</param>
    /// <returns>A new Company instance.</returns>
    /// <exception cref="ArgumentException">Thrown when inputs are invalid.</exception>
    public static Company Create(string name, string address, string phoneNumber, string email)
    {
        // Validate inputs
        ValidateCompanyData(name, phoneNumber, email);
        
        // Trim inputs
        name = name.Trim();
        address = address?.Trim() ?? string.Empty;
        phoneNumber = phoneNumber?.Trim() ?? string.Empty;
        email = email?.Trim() ?? string.Empty;
        
        return new Company(name, address, phoneNumber, email);
    }

    /// <summary>
    /// Validates company data for creation or updates.
    /// </summary>
    /// <param name="name">Company name to validate.</param>
    /// <param name="phoneNumber">Phone number to validate.</param>
    /// <param name="email">Email to validate.</param>
    /// <exception cref="ArgumentException">Thrown when any input is invalid.</exception>
    private static void ValidateCompanyData(string name, string phoneNumber, string email)
    {
        // Validate name
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Company name must not be empty.", nameof(name));
        
        if (name.Length > 100)
            throw new ArgumentException("Company name cannot exceed 100 characters.", nameof(name));
        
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
    /// Activates the company.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Deactivates the company.
    /// </summary>
    public void Deactivate() => IsActive = false;

    /// <summary>
    /// Updates the company name.
    /// </summary>
    /// <param name="name">The new name.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is null or whitespace.</exception>
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Company name must not be empty.", nameof(name));
        
        if (name.Length > 100)
            throw new ArgumentException("Company name cannot exceed 100 characters.", nameof(name));

        Name = name.Trim();
    }

    /// <summary>
    /// Updates the company address.
    /// </summary>
    /// <param name="address">The new address.</param>
    public void SetAddress(string address)
    {
        Address = address?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Updates the company phone number.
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
    /// Updates the company email.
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
    /// Adds a branch to the company's collection.
    /// </summary>
    /// <param name="branch">The branch to add.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="branch"/> is null.</exception>
    public void AddBranch(Branch branch)
    {
        if (branch == null) throw new ArgumentNullException(nameof(branch));
        if (!_branches.Contains(branch))
        {
            _branches.Add(branch);
        }
    }

    /// <summary>
    /// Removes a branch from the company's collection.
    /// </summary>
    /// <param name="branch">The branch to remove.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="branch"/> is null.</exception>
    public void RemoveBranch(Branch branch)
    {
        if (branch is null) throw new ArgumentNullException(nameof(branch));
        _branches.Remove(branch);
    }
}