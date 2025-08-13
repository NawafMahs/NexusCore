using NexusCore.Domain.Common;

namespace NexusCore.Domain.Sensors.Events;

/// <summary>
/// Event raised when a sensor reading exceeds configured thresholds.
/// </summary>
public sealed class SensorThresholdExceededEvent : DomainEvent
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
    /// The sensor name.
    /// </summary>
    public string SensorName { get; }

    /// <summary>
    /// The sensor type.
    /// </summary>
    public string SensorType { get; }

    /// <summary>
    /// The reading value that exceeded threshold.
    /// </summary>
    public decimal Value { get; }

    /// <summary>
    /// The measurement unit.
    /// </summary>
    public string UnitType { get; }

    /// <summary>
    /// The threshold type that was exceeded.
    /// </summary>
    public string ThresholdType { get; }

    /// <summary>
    /// The threshold value that was exceeded.
    /// </summary>
    public decimal ThresholdValue { get; }

    /// <summary>
    /// The amount by which the threshold was exceeded.
    /// </summary>
    public decimal ExceededBy { get; }

    /// <summary>
    /// When the threshold was exceeded.
    /// </summary>
    public DateTime ExceededAt { get; }

    /// <summary>
    /// Duration the value has been beyond threshold (if tracked).
    /// </summary>
    public TimeSpan? DurationBeyondThreshold { get; private set; }

    /// <summary>
    /// Whether this requires immediate attention.
    /// </summary>
    public bool RequiresImmediateAttention { get; }

    /// <summary>
    /// Recommended action to take.
    /// </summary>
    public string? RecommendedAction { get; }

    /// <summary>
    /// The current production batch (if any).
    /// </summary>
    public string? AffectedBatchNumber { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorThresholdExceededEvent"/> class.
    /// </summary>
    public SensorThresholdExceededEvent(
        Guid sensorId,
        Guid machineSensorId,
        Guid machineId,
        string machineSerialNumber,
        string sensorName,
        string sensorType,
        decimal value,
        string unitType,
        string thresholdType,
        decimal thresholdValue,
        DateTime exceededAt,
        bool requiresImmediateAttention,
        string? recommendedAction = null,
        string? affectedBatchNumber = null)
        : base(sensorId, "Sensor")
    {
        MachineSensorId = machineSensorId;
        MachineId = machineId;
        MachineSerialNumber = machineSerialNumber ?? throw new ArgumentNullException(nameof(machineSerialNumber));
        SensorName = sensorName ?? throw new ArgumentNullException(nameof(sensorName));
        SensorType = sensorType ?? throw new ArgumentNullException(nameof(sensorType));
        Value = value;
        UnitType = unitType ?? throw new ArgumentNullException(nameof(unitType));
        ThresholdType = thresholdType ?? throw new ArgumentNullException(nameof(thresholdType));
        ThresholdValue = thresholdValue;
        ExceededBy = Math.Abs(value - thresholdValue);
        ExceededAt = exceededAt;
        RequiresImmediateAttention = requiresImmediateAttention;
        RecommendedAction = recommendedAction;
        AffectedBatchNumber = affectedBatchNumber;
        
        AddMetadata("MachineId", machineId);
        AddMetadata("ThresholdType", thresholdType);
        AddMetadata("ExceededBy", ExceededBy);
        AddMetadata("Critical", requiresImmediateAttention);
        
        if (!string.IsNullOrEmpty(affectedBatchNumber))
        {
            AddMetadata("BatchNumber", affectedBatchNumber);
        }
    }

    /// <summary>
    /// Sets the duration the value has been beyond the threshold.
    /// </summary>
    /// <param name="duration">The duration.</param>
    /// <returns>The event for fluent configuration.</returns>
    public SensorThresholdExceededEvent SetDurationBeyondThreshold(TimeSpan duration)
    {
        DurationBeyondThreshold = duration;
        AddMetadata("DurationMinutes", duration.TotalMinutes);
        return this;
    }
}
