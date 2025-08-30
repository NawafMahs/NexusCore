using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Machines;

/// <summary>
/// Implementation of the machine type write-only repository.
/// </summary>
internal class MachineTypeWriteOnlyRepository : BaseWriteOnlyRepository<MachineType, Guid>, IMachineTypeWriteOnlyRepository
{
    private readonly ApplicationDbContext _dbContext;

    public MachineTypeWriteOnlyRepository(ApplicationDbContext context)
        : base(context)
    {
        _dbContext = context;
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByTypeNameAsync(string typeName)
    {
        if (string.IsNullOrWhiteSpace(typeName))
            return false;

        return await _dbContext.MachineTypes
            .AnyAsync(mt => mt.TypeName == typeName.Trim());
    }

    /// <inheritdoc />
    public async Task<bool> IsUsedByMachinesAsync(Guid machineTypeId)
    {
        return await _dbContext.Machines
            .AnyAsync(m => m.MachineTypeRef == machineTypeId);
    }
}
