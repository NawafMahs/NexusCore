using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Machines.Entities;

namespace NexusCore.Domain.Recipes.Entities;

public class Recipe : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public decimal HeatingTemperature { get; set; }
    public decimal CoolingTemperature { get; set; }
    public decimal PouringTemperature { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<MachineOperationLog> OperationLogs { get; set; } = default!;
}