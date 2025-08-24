using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.IntegrationEvents;

/// <summary>
/// Integration event raised when a company is created.
/// This event is published to external systems and other bounded contexts.
/// </summary>
public sealed class CompanyCreatedIntegrationEvent : IntegrationEvent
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
    /// When the company was created.
    /// </summary>
    public DateTime CreatedAt { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CompanyCreatedIntegrationEvent"/> class.
    /// </summary>
    /// <param name="companyId">The ID of the created company.</param>
    /// <param name="companyName">The name of the company.</param>
    /// <param name="address">The address of the company.</param>
    /// <param name="phoneNumber">The phone number of the company.</param>
    /// <param name="email">The email of the company.</param>
    /// <param name="isActive">Whether the company is active.</param>
    /// <param name="createdAt">When the company was created.</param>
    public CompanyCreatedIntegrationEvent(
        Guid companyId,
        string companyName,
        string? address,
        string? phoneNumber,
        string? email,
        bool isActive,
        DateTime createdAt)
        : base(companyId, "Company", "NexusCore.Dashboard")
    {
        CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
        IsActive = isActive;
        CreatedAt = createdAt;

        // Add metadata for external systems
        AddMetadata("CompanyName", companyName);
        AddMetadata("InitialStatus", isActive ? "Active" : "Inactive");
        AddMetadata("HasContactInfo", !string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(phoneNumber));
    }
}
