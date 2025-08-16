using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Exceptions;

/// <summary>
/// Exception thrown when attempting to add more sensors than allowed to a machine.
/// </summary>
public sealed class MachineSensorLimitExceededException : DomainException
{
    /// <summary>
    /// The machine ID.
    /// </summary>
    public Guid MachineId { get; }

    /// <summary>
    /// The machine serial number.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The current number of sensors.
    /// </summary>
    public int CurrentSensorCount { get; }

    /// <summary>
    /// The maximum allowed sensors.
    /// </summary>
    public int MaximumSensors { get; }

    /// <summary>
    /// The sensor that was attempted to be added.
    /// </summary>
    public string AttemptedSensorName { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineSensorLimitExceededException"/> class.
    /// </summary>
    public MachineSensorLimitExceededException(
        Guid machineId,
        string serialNumber,
        int currentSensorCount,
        int maximumSensors,
        string attemptedSensorName)
        : base(
            $"Cannot add sensor '{attemptedSensorName}' to machine '{serialNumber}'. " +
            $"Maximum sensor limit of {maximumSensors} has been reached.",
            "MACHINE_SENSOR_LIMIT_EXCEEDED")
    {
        MachineId = machineId;
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        CurrentSensorCount = currentSensorCount;
        MaximumSensors = maximumSensors;
        AttemptedSensorName = attemptedSensorName ?? throw new ArgumentNullException(nameof(attemptedSensorName));
        
        WithDetail("MachineId", machineId)
            .WithDetail("SerialNumber", serialNumber)
            .WithDetail("CurrentCount", currentSensorCount)
            .WithDetail("MaximumAllowed", maximumSensors)
            .WithDetail("AttemptedSensor", attemptedSensorName);
    }
}


