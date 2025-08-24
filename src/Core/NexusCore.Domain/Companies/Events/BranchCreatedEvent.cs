using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when a new branch is created.
/// </summary>
public sealed class BranchCreatedEvent : DomainEvent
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
    /// Initializes a new instance of the <see cref="BranchCreatedEvent"/> class.
    /// </summary>
    /// <param name="branchId">The ID of the created branch.</param>
    /// <param name="branchName">The name of the branch.</param>
    /// <param name="address">The address of the branch.</param>
    /// <param name="phoneNumber">The phone number of the branch.</param>
    /// <param name="email">The email of the branch.</param>
    /// <param name="isActive">Whether the branch is active.</param>
    /// <param name="companyId">The ID of the company.</param>
    public BranchCreatedEvent(
        Guid branchId,
        string branchName,
        string? address,
        string? phoneNumber,
        string? email,
        bool isActive,
        Guid companyId)
        : base(branchId, "Branch")
    {
        BranchId = branchId;
        BranchName = branchName ?? throw new ArgumentNullException(nameof(branchName));
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
        IsActive = isActive;
        CompanyId = companyId;

        // Add metadata
        AddMetadata("CompanyId", companyId);
        AddMetadata("InitialStatus", isActive ? "Active" : "Inactive");
    }
}
