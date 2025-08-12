using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Machines.Entities;

public class MachineType : BaseEntity
{
    public string TypeName { get; set; } = default!;
    public string Description { get; set; } = default!;
    public ICollection<Machine> Machines { get; set; } = default!;
}
