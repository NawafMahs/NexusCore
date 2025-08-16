using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when a branch is added to a company.
/// </summary>
public sealed class BranchAddedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the branch that was added.
    /// </summary>
    public Guid BranchId { get; }

    /// <summary>
    /// The name of the branch.
    /// </summary>
    public string BranchName { get; }

    /// <summary>
    /// The address of the branch.
    /// </summary>
    public string? BranchAddress { get; }

    /// <summary>
    /// The total number of branches after addition.
    /// </summary>
    public int TotalBranches { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BranchAddedEvent"/> class.
    /// </summary>
    /// <param name="companyId">The ID of the company.</param>
    /// <param name="branchId">The ID of the added branch.</param>
    /// <param name="branchName">The name of the branch.</param>
    /// <param name="branchAddress">The address of the branch.</param>
    /// <param name="totalBranches">The total number of branches.</param>
    public BranchAddedEvent(
        Guid companyId,
        Guid branchId,
        string branchName,
        string? branchAddress,
        int totalBranches)
        : base(companyId, "Company")
    {
        BranchId = branchId;
        BranchName = branchName ?? throw new ArgumentNullException(nameof(branchName));
        BranchAddress = branchAddress;
        TotalBranches = totalBranches;
    }
}

