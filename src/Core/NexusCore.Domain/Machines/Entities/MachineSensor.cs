using NexusCore.Domain.Sensors.Entities;

namespace NexusCore.Domain.Machines.Entities;

public class MachineSensor
{
    public Guid SensorRef { get; set; }
    public Guid MachineRef { get; set; }
    public Guid SensorTypeRef { get; set; }
    public Sensor Sensor { get; set; } = default!;
    public Machine Machine { get; set; } = default!;
    public MachineType MachineType { get; set; } = default!;
    public string Name { get; set; } = default!;
    public decimal MinValue { get; set; }
    public decimal MaxValue { get; set; }
    public decimal WarningLowThreshold { get; set; }
    public decimal WarningHighThreshold { get; set; }
    public bool IsActive { get; set; }
    public ICollection<SensorReading> Readings { get; set; } = default!;
}
