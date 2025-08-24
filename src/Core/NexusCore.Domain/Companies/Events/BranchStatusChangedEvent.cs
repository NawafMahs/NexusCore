using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when a branch's status changes (activated/deactivated).
/// </summary>
public sealed class BranchStatusChangedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the branch whose status changed.
    /// </summary>
    public Guid BranchId { get; }

    /// <summary>
    /// The name of the branch.
    /// </summary>
    public string BranchName { get; }

    /// <summary>
    /// The ID of the company this branch belongs to.
    /// </summary>
    public Guid CompanyId { get; }

    /// <summary>
    /// The previous status of the branch.
    /// </summary>
    public bool PreviousStatus { get; }

    /// <summary>
    /// The new status of the branch.
    /// </summary>
    public bool NewStatus { get; }

    /// <summary>
    /// The reason for the status change.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// The user who performed the status change.
    /// </summary>
    public string? ChangedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BranchStatusChangedEvent"/> class.
    /// </summary>
    /// <param name="branchId">The ID of the branch.</param>
    /// <param name="branchName">The name of the branch.</param>
    /// <param name="companyId">The ID of the company.</param>
    /// <param name="previousStatus">The previous status.</param>
    /// <param name="newStatus">The new status.</param>
    /// <param name="reason">The reason for the change.</param>
    /// <param name="changedBy">The user who made the change.</param>
    public BranchStatusChangedEvent(
        Guid branchId,
        string branchName,
        Guid companyId,
        bool previousStatus,
        bool newStatus,
        string? reason = null,
        string? changedBy = null)
        : base(branchId, "Branch")
    {
        BranchId = branchId;
        BranchName = branchName ?? throw new ArgumentNullException(nameof(branchName));
        CompanyId = companyId;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        Reason = reason;
        ChangedBy = changedBy;

        if (!string.IsNullOrEmpty(changedBy))
        {
            SetTriggeredBy(changedBy);
        }

        // Add metadata
        AddMetadata("CompanyId", companyId);
        AddMetadata("StatusChange", $"{(previousStatus ? "Active" : "Inactive")} -> {(newStatus ? "Active" : "Inactive")}");
        if (!string.IsNullOrEmpty(reason))
        {
            AddMetadata("ChangeReason", reason);
        }
    }
}
