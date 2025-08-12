using NexusCore.Core.SharedKernel;
using NexusCore.Domain.ValuesObject;

namespace NexusCore.Domain.Machines.Entities;

public class MachineOperationLog : BaseEntity
{
    public Guid MachineRef { get; set; }
    public Machine Machine { get; set; } = default!;
    public string Description { get; set; } = default!;
    public DateTime LogTime { get; set; }
    public SeverityLevelEnum Severity { get; set; }
    public EventData AdData { get; set; } = default!;
}