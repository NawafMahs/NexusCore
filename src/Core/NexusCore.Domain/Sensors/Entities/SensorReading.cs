using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Sensors.Exceptions;

namespace NexusCore.Domain.Sensors.Entities;

/// <summary>
/// Represents a single reading from a sensor at a specific point in time.
/// </summary>
public class SensorReading : BaseEntity
{
    /// <summary>
    /// Gets the reference to the sensor that took this reading.
    /// </summary>
    public Guid SensorRef { get; private set; }

    /// <summary>
    /// Gets the sensor that took this reading.
    /// </summary>
    public Sensor Sensor { get; private set; } = default!;

    /// <summary>
    /// Gets when this reading was taken.
    /// </summary>
    public DateTime Timestamp { get; private set; }

    /// <summary>
    /// Gets the reading value.
    /// </summary>
    public decimal Value { get; private set; }

    /// <summary>
    /// Gets the quality of this reading.
    /// </summary>
    public ReadingQuality Quality { get; private set; }

    /// <summary>
    /// Gets whether this reading has been processed.
    /// </summary>
    public bool IsProcessed { get; private set; }

    /// <summary>
    /// Gets when this reading was processed.
    /// </summary>
    public DateTime? ProcessedAt { get; private set; }

    /// <summary>
    /// Gets any notes or anomalies about this reading.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorReading"/> class.
    /// </summary>
    /// <param name="sensor">The sensor taking the reading.</param>
    /// <param name="value">The reading value.</param>
    /// <param name="timestamp">When the reading was taken.</param>
    /// <exception cref="ArgumentNullException">Thrown when sensor is null.</exception>
    /// <exception cref="InvalidSensorReadingException">Thrown when the reading is invalid.</exception>
    public SensorReading(Sensor sensor, decimal value, DateTime timestamp)
    {
        Sensor = sensor ?? throw new ArgumentNullException(nameof(sensor));
        SensorRef = sensor.Id;
        Timestamp = timestamp;
        
        // Validate the reading based on sensor type
        if (!sensor.IsValidReading(value))
        {
            throw new InvalidSensorReadingException(
                $"Invalid reading value {value} for sensor {sensor.Name} of type {sensor.SensorType}");
        }
        
        Value = value;
        Quality = DetermineQuality(sensor, value);
        IsProcessed = false;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected SensorReading() { }

    /// <summary>
    /// Marks the reading as processed.
    /// </summary>
    public void MarkAsProcessed()
    {
        if (IsProcessed)
            return; // Idempotent
            
        IsProcessed = true;
        ProcessedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds notes to the reading.
    /// </summary>
    /// <param name="notes">The notes to add.</param>
    public void AddNotes(string notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
            return;
            
        Notes = string.IsNullOrEmpty(Notes) 
            ? notes.Trim() 
            : $"{Notes}; {notes.Trim()}";
    }

    /// <summary>
    /// Updates the quality assessment of the reading.
    /// </summary>
    /// <param name="quality">The new quality assessment.</param>
    /// <param name="reason">The reason for the quality change.</param>
    public void UpdateQuality(ReadingQuality quality, string reason)
    {
        if (Quality == quality)
            return;
            
        Quality = quality;
        AddNotes($"Quality changed to {quality}: {reason}");
    }

    /// <summary>
    /// Checks if the reading is within a range.
    /// </summary>
    /// <param name="min">Minimum value.</param>
    /// <param name="max">Maximum value.</param>
    /// <returns>True if within range.</returns>
    public bool IsWithinRange(decimal min, decimal max)
    {
        return Value >= min && Value <= max;
    }

    /// <summary>
    /// Gets the age of the reading.
    /// </summary>
    public TimeSpan GetAge()
    {
        return DateTime.UtcNow - Timestamp;
    }

    /// <summary>
    /// Checks if the reading is stale based on age.
    /// </summary>
    /// <param name="maxAge">Maximum age before considered stale.</param>
    /// <returns>True if stale.</returns>
    public bool IsStale(TimeSpan maxAge)
    {
        return GetAge() > maxAge;
    }

    /// <summary>
    /// Formats the value based on sensor type.
    /// </summary>
    /// <returns>Formatted string representation of the value.</returns>
    public string GetFormattedValue()
    {
        return Sensor.UnitType switch
        {
            MeasurementUnitType.Temperature => $"{Value:F1}°C",
            MeasurementUnitType.Boolean => Value == 1 ? "ON" : "OFF",
            MeasurementUnitType.Percentage => $"{Value:F1}%",
            MeasurementUnitType.Pressure => $"{Value:F2} bar",
            MeasurementUnitType.Flow => $"{Value:F2} L/min",
            _ => Value.ToString("F2")
        };
    }

    /// <summary>
    /// Determines the quality of a reading based on various factors.
    /// </summary>
    private static ReadingQuality DetermineQuality(Sensor sensor, decimal value)
    {
        // For boolean sensors, quality is always good if valid
        if (sensor.UnitType == MeasurementUnitType.Boolean)
        {
            return ReadingQuality.Good;
        }
        
        // For analog sensors, could implement more sophisticated quality checks
        // For now, assume good quality if the reading is valid
        return ReadingQuality.Good;
    }

    /// <summary>
    /// Compares this reading with another reading from the same sensor.
    /// </summary>
    /// <param name="other">The other reading to compare.</param>
    /// <returns>The difference in values.</returns>
    /// <exception cref="ArgumentException">Thrown when readings are from different sensors.</exception>
    public decimal CompareTo(SensorReading other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));
            
        if (SensorRef != other.SensorRef)
            throw new ArgumentException("Cannot compare readings from different sensors.");
            
        return Value - other.Value;
    }

    /// <summary>
    /// Gets a display string for the reading.
    /// </summary>
    public override string ToString()
    {
        return $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] {Sensor?.Name ?? "Unknown"}: {GetFormattedValue()} (Quality: {Quality})";
    }
}

/// <summary>
/// Represents the quality of a sensor reading.
/// </summary>
public enum ReadingQuality
{
    /// <summary>
    /// High quality reading with no issues.
    /// </summary>
    Good = 1,
    
    /// <summary>
    /// Reading is acceptable but may have minor issues.
    /// </summary>
    Fair = 2,
    
    /// <summary>
    /// Reading has significant issues but is still usable.
    /// </summary>
    Poor = 3,
    
    /// <summary>
    /// Reading is unreliable and should not be used.
    /// </summary>
    Bad = 4,
    
    /// <summary>
    /// Reading quality is unknown.
    /// </summary>
    Unknown = 5
}
