using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Machines;

public interface IMachineWriteOnlyRepository : IWriteOnlyRepository<Machine, Guid>
{
    Task UpdateName(Guid id, string name);
}
