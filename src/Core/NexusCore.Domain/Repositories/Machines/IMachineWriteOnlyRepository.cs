using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Machines;

public interface IMachineWriteOnlyRepository : IWriteOnlyRepository<Machine, Guid>
{
    Task UpdateName(Guid id, string name);
    
    /// <summary>
    /// Checks if a machine with the specified serial number exists.
    /// </summary>
    /// <param name="serialNumber">The serial number to check.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a machine with the specified serial number exists; otherwise, false.</returns>
    Task<bool> ExistsBySerialNumberAsync(string serialNumber, CancellationToken cancellationToken = default);
}
