using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Branches;

/// <summary>
/// Repository interface for read-only branch operations.
/// </summary>
public interface IBranchReadOnlyRepository : IReadOnlyRepository<Branch, Guid>
{
    /// <summary>
    /// Gets all active branches.
    /// </summary>
    /// <returns>A list of active branches.</returns>
    Task<List<Branch>> GetAllActiveAsync();

    /// <summary>
    /// Gets all branches for a specific company.
    /// </summary>
    /// <param name="companyId">The company ID.</param>
    /// <returns>A list of branches belonging to the specified company.</returns>
    Task<List<Branch>> GetByCompanyIdAsync(Guid companyId);

    /// <summary>
    /// Gets all active branches for a specific company.
    /// </summary>
    /// <param name="companyId">The company ID.</param>
    /// <returns>A list of active branches belonging to the specified company.</returns>
    Task<List<Branch>> GetActiveByCompanyIdAsync(Guid companyId);
}
