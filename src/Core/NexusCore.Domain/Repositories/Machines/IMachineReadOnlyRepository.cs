using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Machines;

public interface IMachineReadOnlyRepository : IReadOnlyRepository<Machine, Guid>
{
}
