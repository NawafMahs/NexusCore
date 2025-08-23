using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Branches;

/// <summary>
/// Implementation of the branch read-only repository.
/// </summary>
internal class BranchReadOnlyRepository : BaseReadOnlyRepository<Branch, Guid>, IBranchReadOnlyRepository
{
    private readonly ApplicationDbContext _dbContext;

    public BranchReadOnlyRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        : base(contextFactory)
    {
        _dbContext = contextFactory.CreateDbContext();
    }

    /// <inheritdoc />
    public async Task<List<Branch>> GetAllActiveAsync()
    {
        return await _dbContext.Branches
            .Where(b => b.IsActive)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<Branch>> GetByCompanyIdAsync(Guid companyId)
    {
        return await _dbContext.Branches
            .Where(b => b.CompanyRef == companyId)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<Branch>> GetActiveByCompanyIdAsync(Guid companyId)
    {
        return await _dbContext.Branches
            .Where(b => b.CompanyRef == companyId && b.IsActive)
            .ToListAsync();
    }
}
