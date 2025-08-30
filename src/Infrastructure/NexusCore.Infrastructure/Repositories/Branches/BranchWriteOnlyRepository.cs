using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Branches;

internal class BranchWriteOnlyRepository(ApplicationDbContext appDbContext)
    : BaseWriteOnlyRepository<Branch, Guid>(appDbContext), IBranchWriteOnlyRepository
{

    public async Task UpdateNameAsync(Guid id, string name)
    {
        await appDbContext.Branches
                           .Where(b => b.Id.Equals(id))
                           .ExecuteUpdateAsync(branch => branch
                           .SetProperty(b => b.Name, name));
    }

    public async Task UpdateEmailAsync(Guid id, string email)
    {
        await appDbContext.Branches
                          .Where(b => b.Id.Equals(id))
                          .ExecuteUpdateAsync(branch => branch
                          .SetProperty(b => b.Email, email));
    }



    public async Task UpdatePhoneNumberAsync(Guid id, string phoneNumber)
    {
        await appDbContext.Branches
                          .Where(b => b.Id.Equals(id))
                          .ExecuteUpdateAsync(branch => branch
                          .SetProperty(b => b.PhoneNumber, phoneNumber));
    }
    public async Task IsActiveAsync(Guid id, bool isActive)
    {
        await appDbContext.Branches
                          .Where(b => b.Id.Equals(id))
                          .ExecuteUpdateAsync(branch => branch
                          .SetProperty(b => b.IsActive, isActive));
    }

    public async Task UpdateAddressAsync(Guid id, string address)
    {
        await appDbContext.Branches
                           .Where(b => b.Id.Equals(id))
                           .ExecuteUpdateAsync(branch => branch
                           .SetProperty(b => b.Address, address));
    }

    public async Task UpdateCompanyRefAsync(Guid id, Guid companyRef)
    {
        await appDbContext.Branches
                          .Where(b => b.Id.Equals(id))
                          .ExecuteUpdateAsync(branch => branch
                          .SetProperty(b => b.CompanyRef, companyRef));
    }
    

}
