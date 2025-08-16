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
    public Guid SensorId { get; }

    /// <summary>
    /// The invalid reading value.
    /// </summary>
    public object? ReadingValue { get; }

    /// <summary>
    /// The expected reading range or format.
    /// </summary>
    public string? ExpectedRange { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidSensorReadingException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public InvalidSensorReadingException(string message)
        : base(message, "INVALID_SENSOR_READING")
    {
        SensorId = Guid.Empty;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidSensorReadingException"/> class.
    /// </summary>
    /// <param name="sensorId">The sensor ID.</param>
    /// <param name="readingValue">The invalid reading value.</param>
    /// <param name="expectedRange">The expected range or format.</param>
    public InvalidSensorReadingException(
        Guid sensorId,
        object? readingValue,
        string? expectedRange = null)
        : base(
            GetMessage(sensorId, readingValue, expectedRange),
            "INVALID_SENSOR_READING")
    {
        SensorId = sensorId;
        ReadingValue = readingValue;
        ExpectedRange = expectedRange;

        WithDetail("SensorId", sensorId);
        
        if (readingValue != null)
        {
            WithDetail("ReadingValue", readingValue.ToString() ?? "null");
        }
        
        if (!string.IsNullOrEmpty(expectedRange))
        {
            WithDetail("ExpectedRange", expectedRange);
        }
    }

    private static string GetMessage(Guid sensorId, object? readingValue, string? expectedRange)
    {
        var baseMessage = $"Invalid reading value for sensor {sensorId}: {readingValue}";
        
        if (!string.IsNullOrEmpty(expectedRange))
        {
            return $"{baseMessage}. Expected: {expectedRange}";
        }
        
        return baseMessage;
    }
}