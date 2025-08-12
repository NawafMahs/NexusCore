using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Sensors.Entities;

public class Sensor : BaseEntity
{
    public SensorTypeEnum SensorType { get; set; }  // What type of sensor
    public string Name { get; set; } = default!;// "Tank Bottom Temp"
    public int ModBusAddress { get; set; }// Where to read from
    public MeasurementUnitType UnitType { get; set; } // °C, Boolean, etc.
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<SensorReading> Readings { get; set; } = default!;
}
