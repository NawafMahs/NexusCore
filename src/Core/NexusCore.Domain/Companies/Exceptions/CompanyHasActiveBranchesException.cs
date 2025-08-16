using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Exceptions;

/// <summary>
/// Exception thrown when trying to deactivate a company that has active branches.
/// </summary>
public sealed class CompanyHasActiveBranchesException : DomainException
{
    /// <summary>
    /// The ID of the company.
    /// </summary>
    public Guid CompanyId { get; }

    /// <summary>
    /// The name of the company.
    /// </summary>
    public string CompanyName { get; }

    /// <summary>
    /// The number of active branches.
    /// </summary>
    public int ActiveBranchCount { get; }

    /// <summary>
    /// The names of the active branches.
    /// </summary>
    public List<string> ActiveBranchNames { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CompanyHasActiveBranchesException"/> class.
    /// </summary>
    /// <param name="companyId">The company ID.</param>
    /// <param name="companyName">The company name.</param>
    /// <param name="activeBranchCount">The number of active branches.</param>
    /// <param name="activeBranchNames">The names of active branches.</param>
    public CompanyHasActiveBranchesException(
        Guid companyId,
        string companyName,
        int activeBranchCount,
        IEnumerable<string>? activeBranchNames = null)
        : base(
            $"Cannot deactivate company '{companyName}' because it has {activeBranchCount} active branch(es). " +
            "All branches must be deactivated first.",
            "COMPANY_HAS_ACTIVE_BRANCHES")
    {
        CompanyId = companyId;
        CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        ActiveBranchCount = activeBranchCount;
        ActiveBranchNames = activeBranchNames?.ToList() ?? new List<string>();
        
        WithDetail("CompanyId", companyId)
            .WithDetail("CompanyName", companyName)
            .WithDetail("ActiveBranchCount", activeBranchCount);
        
        if (ActiveBranchNames.Any())
        {
            WithDetail("ActiveBranches", string.Join(", ", ActiveBranchNames));
        }
    }
}


