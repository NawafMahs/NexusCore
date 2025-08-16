using NexusCore.Domain.Common;

namespace NexusCore.Domain.Sensors.Events;

/// <summary>
/// Event raised when a sensor is activated.
/// </summary>
public sealed class SensorActivatedEvent : DomainEvent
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
    /// Who activated the sensor.
    /// </summary>
    public string? ActivatedBy { get; set; }

    /// <summary>
    /// The reason for activation.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// When the last calibration was performed.
    /// </summary>
    public DateTime? LastCalibrationDate { get; }

    /// <summary>
    /// Whether calibration is due.
    /// </summary>
    public bool CalibrationDue { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorActivatedEvent"/> class.
    /// </summary>
    public SensorActivatedEvent(
        Guid sensorId,
        string sensorName,
        string sensorType,
        int modBusAddress,
        DateTime? lastCalibrationDate,
        bool calibrationDue,
        string? reason = null)
        : base(sensorId, "Sensor")
    {
        SensorName = sensorName ?? throw new ArgumentNullException(nameof(sensorName));
        SensorType = sensorType ?? throw new ArgumentNullException(nameof(sensorType));
        ModBusAddress = modBusAddress;
        LastCalibrationDate = lastCalibrationDate;
        CalibrationDue = calibrationDue;
        Reason = reason;
        
        AddMetadata("ModBusAddress", modBusAddress);
        
        if (calibrationDue)
        {
            AddMetadata("CalibrationDue", true);
        }
    }
}

