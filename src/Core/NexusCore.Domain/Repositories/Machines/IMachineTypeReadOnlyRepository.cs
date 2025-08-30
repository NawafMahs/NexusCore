using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Machines;

/// <summary>
/// Repository interface for read-only machine type operations.
/// </summary>
public interface IMachineTypeReadOnlyRepository : IReadOnlyRepository<MachineType, Guid>
{
    /// <summary>
    /// Gets all active machine types.
    /// </summary>
    /// <returns>A list of active machine types.</returns>
    Task<List<MachineType>> GetAllActiveAsync();

    /// <summary>
    /// Gets a machine type by name.
    /// </summary>
    /// <param name="typeName">The machine type name to search for.</param>
    /// <returns>The machine type with the specified name, or null if not found.</returns>
    Task<MachineType?> GetByTypeNameAsync(string typeName);
}
