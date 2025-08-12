using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Sensors.Entities;

public class SensorType : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public ICollection<Sensor> Sensors { get; set; } = default!;
}
