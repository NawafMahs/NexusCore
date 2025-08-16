using NexusCore.Domain.Common;

namespace NexusCore.Domain.Sensors.Events;

/// <summary>
/// Event raised when a sensor is deactivated.
/// </summary>
public sealed class SensorDeactivatedEvent : DomainEvent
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
    /// The reason for deactivation.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// Who deactivated the sensor.
    /// </summary>
    public string DeactivatedBy { get; }

    /// <summary>
    /// Number of readings in history.
    /// </summary>
    public int TotalReadings { get; }

    /// <summary>
    /// The last reading value (if any).
    /// </summary>
    public decimal? LastReadingValue { get; }

    /// <summary>
    /// When the last reading was taken.
    /// </summary>
    public DateTime? LastReadingTimestamp { get; }

    /// <summary>
    /// Whether the sensor is attached to any machines.
    /// </summary>
    public bool IsAttachedToMachines { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorDeactivatedEvent"/> class.
    /// </summary>
    public SensorDeactivatedEvent(
        Guid sensorId,
        string sensorName,
        string sensorType,
        int modBusAddress,
        string reason,
        string deactivatedBy,
        int totalReadings,
        decimal? lastReadingValue = null,
        DateTime? lastReadingTimestamp = null,
        bool isAttachedToMachines = false)
        : base(sensorId, "Sensor")
    {
        SensorName = sensorName ?? throw new ArgumentNullException(nameof(sensorName));
        SensorType = sensorType ?? throw new ArgumentNullException(nameof(sensorType));
        ModBusAddress = modBusAddress;
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
        DeactivatedBy = deactivatedBy ?? throw new ArgumentNullException(nameof(deactivatedBy));
        TotalReadings = totalReadings;
        LastReadingValue = lastReadingValue;
        LastReadingTimestamp = lastReadingTimestamp;
        IsAttachedToMachines = isAttachedToMachines;
        
        SetTriggeredBy(deactivatedBy);
        AddMetadata("Reason", reason);
        AddMetadata("TotalReadings", totalReadings);
        
        if (isAttachedToMachines)
        {
            AddMetadata("AttachedToMachines", true);
        }
    }
}

