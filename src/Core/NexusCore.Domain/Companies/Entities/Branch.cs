using NexusCore.Core.SharedKernel;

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
    public Branch(string name, string address, string phoneNumber, string email, Company company)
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
    public void SetPhoneNumber(string phoneNumber)
    {
        PhoneNumber = phoneNumber?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Updates the branch email.
    /// </summary>
    /// <param name="email">The new email.</param>
    public void SetEmail(string email)
    {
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
} 