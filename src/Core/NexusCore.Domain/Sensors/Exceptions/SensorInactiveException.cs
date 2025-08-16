using NexusCore.Domain.Common;

namespace NexusCore.Domain.Sensors.Exceptions;

/// <summary>
/// Exception thrown when an operation is attempted on an inactive sensor.
/// </summary>
public sealed class SensorInactiveException : DomainException
{
    /// <summary>
    /// The sensor ID.
    /// </summary>
    public Guid SensorId { get; }

    /// <summary>
    /// The sensor name.
    /// </summary>
    public string SensorName { get; }

    /// <summary>
    /// The sensor type.
    /// </summary>
    public string SensorType { get; }

    /// <summary>
    /// The attempted operation.
    /// </summary>
    public string AttemptedOperation { get; }

    /// <summary>
    /// When the sensor was deactivated.
    /// </summary>
    public DateTime? DeactivatedAt { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorInactiveException"/> class.
    /// </summary>
    public SensorInactiveException(
        Guid sensorId,
        string sensorName,
        string sensorType,
        string attemptedOperation,
        DateTime? deactivatedAt = null)
        : base(
            $"Cannot perform '{attemptedOperation}' on inactive sensor '{sensorName}' of type '{sensorType}'.",
            "SENSOR_INACTIVE")
    {
        SensorId = sensorId;
        SensorName = sensorName ?? throw new ArgumentNullException(nameof(sensorName));
        SensorType = sensorType ?? throw new ArgumentNullException(nameof(sensorType));
        AttemptedOperation = attemptedOperation ?? throw new ArgumentNullException(nameof(attemptedOperation));
        DeactivatedAt = deactivatedAt;
        
        WithDetail("SensorId", sensorId)
            .WithDetail("SensorName", sensorName)
            .WithDetail("SensorType", sensorType)
            .WithDetail("Operation", attemptedOperation);
        
        if (deactivatedAt.HasValue)
        {
            WithDetail("DeactivatedAt", deactivatedAt.Value.ToString("yyyy-MM-dd HH:mm:ss"));
        }
    }
}


