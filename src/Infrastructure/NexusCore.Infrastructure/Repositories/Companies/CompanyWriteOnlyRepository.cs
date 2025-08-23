using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Companies;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Companies;

/// <summary>
/// Implementation of the company write-only repository.
/// </summary>
internal class CompanyWriteOnlyRepository : BaseWriteOnlyRepository<Company, Guid>, ICompanyWriteOnlyRepository
{
    private readonly ApplicationDbContext _appDbContext;

    public CompanyWriteOnlyRepository(ApplicationDbContext appDbContext)
        : base(appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task UpdateNameAsync(Guid id, string name)
    {
        await _appDbContext.Companies
            .Where(c => c.Id.Equals(id))
            .ExecuteUpdateAsync(company => company
                .SetProperty(c => c.Name, name));
    }

    public async Task UpdateAddressAsync(Guid id, string address)
    {
        await _appDbContext.Companies
            .Where(c => c.Id.Equals(id))
            .ExecuteUpdateAsync(company => company
                .SetProperty(c => c.Address, address));
    }

    public async Task UpdatePhoneNumberAsync(Guid id, string phoneNumber)
    {
        await _appDbContext.Companies
            .Where(c => c.Id.Equals(id))
            .ExecuteUpdateAsync(company => company
                .SetProperty(c => c.PhoneNumber, phoneNumber));
    }

    public async Task UpdateEmailAsync(Guid id, string email)
    {
        await _appDbContext.Companies
            .Where(c => c.Id.Equals(id))
            .ExecuteUpdateAsync(company => company
                .SetProperty(c => c.Email, email));
    }

    public async Task IsActiveAsync(Guid id, bool isActive)
    {
        await _appDbContext.Companies
            .Where(c => c.Id.Equals(id))
            .ExecuteUpdateAsync(company => company
                .SetProperty(c => c.IsActive, isActive));
    }
}
