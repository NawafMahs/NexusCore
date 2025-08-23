using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Companies;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Companies;

/// <summary>
/// Implementation of the company read-only repository.
/// </summary>
internal class CompanyReadOnlyRepository : BaseReadOnlyRepository<Company, Guid>, ICompanyReadOnlyRepository
{
    private readonly ApplicationDbContext _dbContext;

    public CompanyReadOnlyRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        : base(contextFactory)
    {
        _dbContext = contextFactory.CreateDbContext();
    }

    /// <inheritdoc />
    public async Task<List<Company>> GetAllActiveAsync()
    {
        return await _dbContext.Companies
            .Where(c => c.IsActive)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Company?> GetByNameAsync(string name)
    {
        return await _dbContext.Companies
            .FirstOrDefaultAsync(c => c.Name == name);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _dbContext.Companies
            .AnyAsync(c => c.Name == name);
    }
}
