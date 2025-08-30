using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Machines;

/// <summary>
/// Repository interface for write-only machine type operations.
/// </summary>
public interface IMachineTypeWriteOnlyRepository : IWriteOnlyRepository<MachineType, Guid>
{
    /// <summary>
    /// Checks if a machine type with the specified name exists.
    /// </summary>
    /// <param name="typeName">The type name to check.</param>
    /// <returns>True if a machine type with the specified name exists; otherwise, false.</returns>
    Task<bool> ExistsByTypeNameAsync(string typeName);

    /// <summary>
    /// Checks if the machine type is being used by any machines.
    /// </summary>
    /// <param name="machineTypeId">The machine type ID to check.</param>
    /// <returns>True if the machine type is being used; otherwise, false.</returns>
    Task<bool> IsUsedByMachinesAsync(Guid machineTypeId);
}


