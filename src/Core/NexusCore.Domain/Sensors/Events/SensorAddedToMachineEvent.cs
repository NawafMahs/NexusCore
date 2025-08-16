using NexusCore.Domain.Common;

namespace NexusCore.Domain.Sensors.Events;

/// <summary>
/// Event raised when a sensor is added to a machine.
/// </summary>
public sealed class SensorAddedToMachineEvent : DomainEvent
{
    /// <summary>
    /// The machine sensor configuration ID.
    /// </summary>
    public Guid MachineSensorId { get; }

    /// <summary>
    /// The machine ID.
    /// </summary>
    public Guid MachineId { get; }

    /// <summary>
    /// The machine serial number.
    /// </summary>
    public string MachineSerialNumber { get; }

    /// <summary>
    /// The sensor name as configured for this machine.
    /// </summary>
    public string ConfiguredName { get; }

    /// <summary>
    /// The sensor type.
    /// </summary>
    public string SensorType { get; }

    /// <summary>
    /// The minimum operating value.
    /// </summary>
    public decimal MinValue { get; }

    /// <summary>
    /// The maximum operating value.
    /// </summary>
    public decimal MaxValue { get; }

    /// <summary>
    /// Warning low threshold.
    /// </summary>
    public decimal WarningLowThreshold { get; }

    /// <summary>
    /// Warning high threshold.
    /// </summary>
    public decimal WarningHighThreshold { get; }

    /// <summary>
    /// The measurement unit.
    /// </summary>
    public string UnitType { get; }

    /// <summary>
    /// Who added the sensor.
    /// </summary>
    public string AddedBy { get; }

    /// <summary>
    /// The total number of sensors on the machine after addition.
    /// </summary>
    public int TotalSensors { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorAddedToMachineEvent"/> class.
    /// </summary>
    public SensorAddedToMachineEvent(
        Guid sensorId,
        Guid machineSensorId,
        Guid machineId,
        string machineSerialNumber,
        string configuredName,
        string sensorType,
        decimal minValue,
        decimal maxValue,
        decimal warningLowThreshold,
        decimal warningHighThreshold,
        string unitType,
        string addedBy,
        int totalSensors)
        : base(sensorId, "Sensor")
    {
        MachineSensorId = machineSensorId;
        MachineId = machineId;
        MachineSerialNumber = machineSerialNumber ?? throw new ArgumentNullException(nameof(machineSerialNumber));
        ConfiguredName = configuredName ?? throw new ArgumentNullException(nameof(configuredName));
        SensorType = sensorType ?? throw new ArgumentNullException(nameof(sensorType));
        MinValue = minValue;
        MaxValue = maxValue;
        WarningLowThreshold = warningLowThreshold;
        WarningHighThreshold = warningHighThreshold;
        UnitType = unitType ?? throw new ArgumentNullException(nameof(unitType));
        AddedBy = addedBy ?? throw new ArgumentNullException(nameof(addedBy));
        TotalSensors = totalSensors;
        
        SetTriggeredBy(addedBy);
        AddMetadata("MachineId", machineId);
        AddMetadata("MachineSensorId", machineSensorId);
        AddMetadata("TotalSensors", totalSensors);
    }
}

