using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Sensors.Entities;

public class SensorReading : BaseEntity
{
    public Guid SensorRef { get; set; }      // Which sensor?
    public Sensor Sensor { get; set; } = default!;
    public DateTime Timestamp { get; set; } // When was this reading?
    public decimal Value { get; set; }      // What was the value?
}
