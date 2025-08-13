using NexusCore.Domain.Common;

namespace NexusCore.Domain.Sensors.Exceptions;

/// <summary>
/// Exception thrown when a sensor reading is invalid.
/// </summary>
public sealed class InvalidSensorReadingException : DomainException
{
    /// <summary>
    /// The sensor ID.
    /// </summary>
    public Guid? SensorId { get; }

    /// <summary>
    /// The sensor name.
    /// </summary>
    public string? SensorName { get; }

    /// <summary>
    /// The sensor type.
    /// </summary>
    public string? SensorType { get; }

    /// <summary>
    /// The invalid reading value.
    /// </summary>
    public decimal Value { get; }

    /// <summary>
    /// The expected range minimum.
    /// </summary>
    public decimal? ExpectedMin { get; }

    /// <summary>
    /// The expected range maximum.
    /// </summary>
    public decimal? ExpectedMax { get; }

    /// <summary>
    /// The measurement unit type.
    /// </summary>
    public string? UnitType { get; }

    /// <summary>
    /// The reason for invalidity.
    /// </summary>
    public string InvalidReason { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidSensorReadingException"/> class with a simple message.
    /// </summary>
    /// <param name="message">The error message.</param>
    public InvalidSensorReadingException(string message)
        : base(message, "SENSOR_INVALID_READING")
    {
        InvalidReason = "Unspecified";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidSensorReadingException"/> class.
    /// </summary>
    public InvalidSensorReadingException(
        Guid sensorId,
        string sensorName,
        string sensorType,
        decimal value,
        string unitType,
        string invalidReason,
        decimal? expectedMin = null,
        decimal? expectedMax = null)
        : base(
            GetMessage(sensorName, value, unitType, invalidReason, expectedMin, expectedMax),
            "SENSOR_INVALID_READING")
    {
        SensorId = sensorId;
        SensorName = sensorName;
        SensorType = sensorType;
        Value = value;
        UnitType = unitType;
        InvalidReason = invalidReason ?? throw new ArgumentNullException(nameof(invalidReason));
        ExpectedMin = expectedMin;
        ExpectedMax = expectedMax;
        
        WithDetail("SensorId", sensorId)
            .WithDetail("SensorName", sensorName ?? "Unknown")
            .WithDetail("SensorType", sensorType ?? "Unknown")
            .WithDetail("Value", value)
            .WithDetail("UnitType", unitType ?? "Unknown")
            .WithDetail("Reason", invalidReason);
        
        if (expectedMin.HasValue && expectedMax.HasValue)
        {
            WithDetail("ExpectedRange", $"{expectedMin.Value} - {expectedMax.Value}");
        }
    }

    private static string GetMessage(
        string? sensorName, 
        decimal value, 
        string? unitType,
        string reason,
        decimal? min,
        decimal? max)
    {
        var sensor = string.IsNullOrEmpty(sensorName) ? "sensor" : $"sensor '{sensorName}'";
        var unit = string.IsNullOrEmpty(unitType) ? "" : $" {unitType}";
        
        if (min.HasValue && max.HasValue)
        {
            return $"Invalid reading {value}{unit} from {sensor}. {reason}. " +
                   $"Expected range: {min.Value} - {max.Value}{unit}.";
        }
        
        return $"Invalid reading {value}{unit} from {sensor}. {reason}.";
    }

    /// <summary>
    /// Creates an exception for out-of-range values.
    /// </summary>
    public static InvalidSensorReadingException OutOfRange(
        Guid sensorId,
        string sensorName,
        string sensorType,
        decimal value,
        decimal min,
        decimal max,
        string unitType)
    {
        return new InvalidSensorReadingException(
            sensorId,
            sensorName,
            sensorType,
            value,
            unitType,
            "Value is outside the valid range",
            min,
            max);
    }

    /// <summary>
    /// Creates an exception for invalid boolean values.
    /// </summary>
    public static InvalidSensorReadingException InvalidBoolean(
        Guid sensorId,
        string sensorName,
        decimal value)
    {
        return new InvalidSensorReadingException(
            sensorId,
            sensorName,
            "Boolean",
            value,
            "Boolean",
            $"Boolean sensors must have values of 0 or 1. Received: {value}");
    }
}
