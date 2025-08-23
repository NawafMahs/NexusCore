using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Machines;

internal class MachineReadOnlyRepository(IDbContextFactory<ApplicationDbContext> appDbContext
    ) : BaseReadOnlyRepository<Machine, Guid>(appDbContext), IMachineReadOnlyRepository
{
}
