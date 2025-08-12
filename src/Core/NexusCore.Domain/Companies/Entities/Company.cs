using NexusCore.Core.SharedKernel;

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
    public Company(string name, string address, string phoneNumber, string email)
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
    public void SetPhoneNumber(string phoneNumber)
    {
        PhoneNumber = phoneNumber?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Updates the company email.
    /// </summary>
    /// <param name="email">The new email.</param>
    public void SetEmail(string email)
    {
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




