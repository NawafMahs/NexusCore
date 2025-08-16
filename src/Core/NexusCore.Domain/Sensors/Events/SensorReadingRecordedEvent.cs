using NexusCore.Domain.Common;

namespace NexusCore.Domain.Sensors.Events;

/// <summary>
/// Event raised when a sensor reading is recorded.
/// </summary>
public sealed class SensorReadingRecordedEvent : DomainEvent
{
    /// <summary>
    /// The sensor name.
    /// </summary>
    public string SensorName { get; }

    /// <summary>
    /// The sensor type.
    /// </summary>
    public string SensorType { get; }

    /// <summary>
    /// The ModBus address.
    /// </summary>
    public int ModBusAddress { get; }

    /// <summary>
    /// The reading value.
    /// </summary>
    public decimal Value { get; }

    /// <summary>
    /// The measurement unit type.
    /// </summary>
    public string UnitType { get; }

    /// <summary>
    /// The reading quality.
    /// </summary>
    public string Quality { get; }

    /// <summary>
    /// When the reading was taken.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// The machine this sensor is attached to (if any).
    /// </summary>
    public Guid? MachineId { get; }

    /// <summary>
    /// Whether the reading is within normal range.
    /// </summary>
    public bool IsNormalRange { get; }

    /// <summary>
    /// Threshold status if evaluated against machine sensor thresholds.
    /// </summary>
    public string? ThresholdStatus { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorReadingRecordedEvent"/> class.
    /// </summary>
    public SensorReadingRecordedEvent(
        Guid sensorId,
        string sensorName,
        string sensorType,
        int modBusAddress,
        decimal value,
        string unitType,
        string quality,
        DateTime timestamp,
        Guid? machineId = null,
        bool isNormalRange = true,
        string? thresholdStatus = null)
        : base(sensorId, "Sensor")
    {
        SensorName = sensorName ?? throw new ArgumentNullException(nameof(sensorName));
        SensorType = sensorType ?? throw new ArgumentNullException(nameof(sensorType));
        ModBusAddress = modBusAddress;
        Value = value;
        UnitType = unitType ?? throw new ArgumentNullException(nameof(unitType));
        Quality = quality ?? throw new ArgumentNullException(nameof(quality));
        Timestamp = timestamp;
        MachineId = machineId;
        IsNormalRange = isNormalRange;
        ThresholdStatus = thresholdStatus;
        
        AddMetadata("Value", value);
        AddMetadata("Quality", quality);
        
        if (machineId.HasValue)
        {
            AddMetadata("MachineId", machineId.Value);
        }
        
        if (!string.IsNullOrEmpty(thresholdStatus))
        {
            AddMetadata("ThresholdStatus", thresholdStatus);
        }
    }
}

