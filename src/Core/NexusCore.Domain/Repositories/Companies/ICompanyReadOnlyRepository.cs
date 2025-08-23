using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Companies;

/// <summary>
/// Repository interface for read-only company operations.
/// </summary>
public interface ICompanyReadOnlyRepository : IReadOnlyRepository<Company, Guid>
{
    /// <summary>
    /// Gets all active companies.
    /// </summary>
    /// <returns>A list of active companies.</returns>
    Task<List<Company>> GetAllActiveAsync();
    
    /// <summary>
    /// Gets a company by name.
    /// </summary>
    /// <param name="name">The company name to search for.</param>
    /// <returns>The company with the specified name, or null if not found.</returns>
    Task<Company?> GetByNameAsync(string name);
    
    /// <summary>
    /// Checks if a company exists with the specified name.
    /// </summary>
    /// <param name="name">The company name to check.</param>
    /// <returns>True if a company with the specified name exists; otherwise, false.</returns>
    Task<bool> ExistsByNameAsync(string name);
}
