using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Machines;

internal class MachineWriteOnlyRepository(ApplicationDbContext appDbContext)
    : BaseWriteOnlyRepository<Machine, Guid>(appDbContext), IMachineWriteOnlyRepository
{
    public async Task UpdateName(Guid id, string name)
    {
        await appDbContext.Machines
                           .Where(m => m.Id.Equals(id))
                           .ExecuteUpdateAsync(machine => machine
                           .SetProperty(m => m.Name, name));
    }

    /// <inheritdoc />
    public async Task<bool> ExistsBySerialNumberAsync(string serialNumber, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(serialNumber))
            return false;

        return await appDbContext.Machines
            .AnyAsync(m => m.SerialNumber == serialNumber.Trim(), cancellationToken);
    }
}
