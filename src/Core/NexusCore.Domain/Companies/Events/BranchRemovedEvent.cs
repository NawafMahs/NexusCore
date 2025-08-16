using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when a branch is removed from a company.
/// </summary>
public sealed class BranchRemovedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the branch that was removed.
    /// </summary>
    public Guid BranchId { get; }

    /// <summary>
    /// The name of the branch that was removed.
    /// </summary>
    public string BranchName { get; }

    /// <summary>
    /// The reason for removal.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// Who removed the branch.
    /// </summary>
    public string RemovedBy { get; }

    /// <summary>
    /// The total number of branches after removal.
    /// </summary>
    public int RemainingBranches { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BranchRemovedEvent"/> class.
    /// </summary>
    /// <param name="companyId">The ID of the company.</param>
    /// <param name="branchId">The ID of the removed branch.</param>
    /// <param name="branchName">The name of the branch.</param>
    /// <param name="reason">The reason for removal.</param>
    /// <param name="removedBy">Who removed the branch.</param>
    /// <param name="remainingBranches">The remaining number of branches.</param>
    public BranchRemovedEvent(
        Guid companyId,
        Guid branchId,
        string branchName,
        string? reason,
        string removedBy,
        int remainingBranches)
        : base(companyId, "Company")
    {
        BranchId = branchId;
        BranchName = branchName ?? throw new ArgumentNullException(nameof(branchName));
        Reason = reason;
        RemovedBy = removedBy ?? throw new ArgumentNullException(nameof(removedBy));
        RemainingBranches = remainingBranches;
    }
}

