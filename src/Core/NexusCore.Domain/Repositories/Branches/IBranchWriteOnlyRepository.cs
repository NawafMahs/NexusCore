using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Branches;

public interface IBranchWriteOnlyRepository : IWriteOnlyRepository<Branch, Guid>
{
    Task UpdateNameAsync(Guid id, string name);
    Task UpdateAddressAsync(Guid id, string address);
    Task UpdatePhoneNumberAsync(Guid id, string phoneNumber);
    Task UpdateEmailAsync(Guid id, string email);
    Task IsActiveAsync(Guid id, bool isActive);
    Task UpdateCompanyRefAsync(Guid id, Guid companyRef);
}
