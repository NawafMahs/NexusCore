using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when a branch is updated.
/// </summary>
public sealed class BranchUpdatedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the updated branch.
    /// </summary>
    public Guid BranchId { get; }

    /// <summary>
    /// The name of the updated branch.
    /// </summary>
    public string BranchName { get; }

    /// <summary>
    /// The properties that were updated.
    /// </summary>
    public Dictionary<string, object> UpdatedProperties { get; }

    /// <summary>
    /// The user who performed the update.
    /// </summary>
    public string? UpdatedBy { get; }

    /// <summary>
    /// The ID of the company this branch belongs to.
    /// </summary>
    public Guid CompanyId { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BranchUpdatedEvent"/> class.
    /// </summary>
    /// <param name="branchId">The ID of the updated branch.</param>
    /// <param name="branchName">The name of the branch.</param>
    /// <param name="updatedProperties">The properties that were updated.</param>
    /// <param name="companyId">The ID of the company.</param>
    /// <param name="updatedBy">The user who performed the update.</param>
    public BranchUpdatedEvent(
        Guid branchId,
        string branchName,
        Dictionary<string, object> updatedProperties,
        Guid companyId,
        string? updatedBy = null)
        : base(branchId, "Branch")
    {
        BranchId = branchId;
        BranchName = branchName ?? throw new ArgumentNullException(nameof(branchName));
        UpdatedProperties = updatedProperties ?? throw new ArgumentNullException(nameof(updatedProperties));
        CompanyId = companyId;
        UpdatedBy = updatedBy;

        if (!string.IsNullOrEmpty(updatedBy))
        {
            SetTriggeredBy(updatedBy);
        }

        // Add metadata about the update
        AddMetadata("CompanyId", companyId);
        AddMetadata("UpdatedPropertyCount", updatedProperties.Count);
        AddMetadata("UpdatedPropertyNames", string.Join(", ", updatedProperties.Keys));
    }
}
