using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when a branch is deleted.
/// </summary>
public sealed class BranchDeletedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the deleted branch.
    /// </summary>
    public Guid BranchId { get; }

    /// <summary>
    /// The name of the deleted branch.
    /// </summary>
    public string BranchName { get; }

    /// <summary>
    /// The ID of the company this branch belonged to.
    /// </summary>
    public Guid CompanyId { get; }

    /// <summary>
    /// The reason for deletion.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// The user who performed the deletion.
    /// </summary>
    public string? DeletedBy { get; }

    /// <summary>
    /// Whether the branch was active when deleted.
    /// </summary>
    public bool WasActive { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BranchDeletedEvent"/> class.
    /// </summary>
    /// <param name="branchId">The ID of the deleted branch.</param>
    /// <param name="branchName">The name of the branch.</param>
    /// <param name="companyId">The ID of the company.</param>
    /// <param name="wasActive">Whether the branch was active when deleted.</param>
    /// <param name="reason">The reason for deletion.</param>
    /// <param name="deletedBy">The user who performed the deletion.</param>
    public BranchDeletedEvent(
        Guid branchId,
        string branchName,
        Guid companyId,
        bool wasActive,
        string? reason = null,
        string? deletedBy = null)
        : base(branchId, "Branch")
    {
        BranchId = branchId;
        BranchName = branchName ?? throw new ArgumentNullException(nameof(branchName));
        CompanyId = companyId;
        WasActive = wasActive;
        Reason = reason;
        DeletedBy = deletedBy;

        if (!string.IsNullOrEmpty(deletedBy))
        {
            SetTriggeredBy(deletedBy);
        }

        // Add metadata
        AddMetadata("CompanyId", companyId);
        AddMetadata("WasActive", wasActive);
        if (!string.IsNullOrEmpty(reason))
        {
            AddMetadata("DeletionReason", reason);
        }
    }
}
