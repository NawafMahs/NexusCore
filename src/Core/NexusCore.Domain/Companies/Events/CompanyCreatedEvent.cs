using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when a new company is created.
/// </summary>
public sealed class CompanyCreatedEvent : DomainEvent
{
    /// <summary>
    /// The name of the created company.
    /// </summary>
    public string CompanyName { get; }

    /// <summary>
    /// The address of the company.
    /// </summary>
    public string? Address { get; }

    /// <summary>
    /// The phone number of the company.
    /// </summary>
    public string? PhoneNumber { get; }

    /// <summary>
    /// The email of the company.
    /// </summary>
    public string? Email { get; }

    /// <summary>
    /// Whether the company was created as active.
    /// </summary>
    public bool IsActive { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CompanyCreatedEvent"/> class.
    /// </summary>
    /// <param name="companyId">The ID of the created company.</param>
    /// <param name="companyName">The name of the company.</param>
    /// <param name="address">The company address.</param>
    /// <param name="phoneNumber">The company phone number.</param>
    /// <param name="email">The company email.</param>
    /// <param name="isActive">Whether the company is active.</param>
    public CompanyCreatedEvent(
        Guid companyId,
        string companyName,
        string? address = null,
        string? phoneNumber = null,
        string? email = null,
        bool isActive = true)
        : base(companyId, "Company")
    {
        CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
        IsActive = isActive;
    }
}
