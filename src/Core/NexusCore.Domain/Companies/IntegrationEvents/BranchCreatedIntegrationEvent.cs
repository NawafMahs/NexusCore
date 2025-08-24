using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.IntegrationEvents;

/// <summary>
/// Integration event raised when a branch is created.
/// This event is published to external systems and other bounded contexts.
/// </summary>
public sealed class BranchCreatedIntegrationEvent : IntegrationEvent
{
    /// <summary>
    /// The ID of the created branch.
    /// </summary>
    public Guid BranchId { get; }

    /// <summary>
    /// The name of the created branch.
    /// </summary>
    public string BranchName { get; }

    /// <summary>
    /// The address of the branch.
    /// </summary>
    public string? Address { get; }

    /// <summary>
    /// The phone number of the branch.
    /// </summary>
    public string? PhoneNumber { get; }

    /// <summary>
    /// The email of the branch.
    /// </summary>
    public string? Email { get; }

    /// <summary>
    /// Whether the branch was created as active.
    /// </summary>
    public bool IsActive { get; }

    /// <summary>
    /// The ID of the company this branch belongs to.
    /// </summary>
    public Guid CompanyId { get; }

    /// <summary>
    /// The name of the company this branch belongs to.
    /// </summary>
    public string CompanyName { get; }

    /// <summary>
    /// When the branch was created.
    /// </summary>
    public DateTime CreatedAt { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BranchCreatedIntegrationEvent"/> class.
    /// </summary>
    /// <param name="branchId">The ID of the created branch.</param>
    /// <param name="branchName">The name of the branch.</param>
    /// <param name="address">The address of the branch.</param>
    /// <param name="phoneNumber">The phone number of the branch.</param>
    /// <param name="email">The email of the branch.</param>
    /// <param name="isActive">Whether the branch is active.</param>
    /// <param name="companyId">The ID of the company.</param>
    /// <param name="companyName">The name of the company.</param>
    /// <param name="createdAt">When the branch was created.</param>
    public BranchCreatedIntegrationEvent(
        Guid branchId,
        string branchName,
        string? address,
        string? phoneNumber,
        string? email,
        bool isActive,
        Guid companyId,
        string companyName,
        DateTime createdAt)
        : base(branchId, "Branch", "NexusCore.Dashboard")
    {
        BranchId = branchId;
        BranchName = branchName ?? throw new ArgumentNullException(nameof(branchName));
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
        IsActive = isActive;
        CompanyId = companyId;
        CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        CreatedAt = createdAt;

        // Add metadata for external systems
        AddMetadata("BranchName", branchName);
        AddMetadata("CompanyId", companyId);
        AddMetadata("CompanyName", companyName);
        AddMetadata("InitialStatus", isActive ? "Active" : "Inactive");
        AddMetadata("HasContactInfo", !string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(phoneNumber));
    }
}
