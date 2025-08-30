using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Machines;

/// <summary>
/// Implementation of the machine type read-only repository.
/// </summary>
internal class MachineTypeReadOnlyRepository : BaseReadOnlyRepository<MachineType, Guid>, IMachineTypeReadOnlyRepository
{
    private readonly ApplicationDbContext _dbContext;

    public MachineTypeReadOnlyRepository(ApplicationDbContext context)
        : base(context)
    {
        _dbContext = context;
    }

    /// <inheritdoc />
    public async Task<List<MachineType>> GetAllActiveAsync()
    {
        return await _dbContext.MachineTypes
            .Where(mt => mt.IsActive)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<MachineType?> GetByTypeNameAsync(string typeName)
    {
        if (string.IsNullOrWhiteSpace(typeName))
            return null;

        return await _dbContext.MachineTypes
            .FirstOrDefaultAsync(mt => mt.TypeName == typeName.Trim());
    }
}
