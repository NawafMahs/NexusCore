using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Domain.ValuesObject;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents the association between a machine and a sensor, with specific configuration.
/// Acts as a configured instance of a sensor for a specific machine.
/// </summary>
public class MachineSensor : BaseEntity
{
    private readonly List<SensorReading> _readings = new();

    /// <summary>
    /// Gets the reference to the sensor.
    /// </summary>
    public Guid SensorRef { get; private set; }

    /// <summary>
    /// Gets the reference to the machine.
    /// </summary>
    public Guid MachineRef { get; private set; }

    /// <summary>
    /// Gets the sensor.
    /// </summary>
    public Sensor Sensor { get; private set; } = default!;

    /// <summary>
    /// Gets the machine this sensor is attached to.
    /// </summary>
    public Machine Machine { get; private set; } = default!;

    /// <summary>
    /// Gets the display name for this sensor on this machine.
    /// </summary>
    public string Name { get; private set; } = default!;

    /// <summary>
    /// Gets the minimum expected value for this sensor.
    /// </summary>
    public decimal MinValue { get; private set; }

    /// <summary>
    /// Gets the maximum expected value for this sensor.
    /// </summary>
    public decimal MaxValue { get; private set; }

    /// <summary>
    /// Gets the low warning threshold.
    /// </summary>
    public decimal WarningLowThreshold { get; private set; }

    /// <summary>
    /// Gets the high warning threshold.
    /// </summary>
    public decimal WarningHighThreshold { get; private set; }

    /// <summary>
    /// Gets the critical low threshold.
    /// </summary>
    public decimal? CriticalLowThreshold { get; private set; }

    /// <summary>
    /// Gets the critical high threshold.
    /// </summary>
    public decimal? CriticalHighThreshold { get; private set; }

    /// <summary>
    /// Gets whether this sensor is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets when this sensor was configured for this machine.
    /// </summary>
    public DateTime ConfiguredAt { get; private set; }

    /// <summary>
    /// Gets the last calibration date.
    /// </summary>
    public DateTime? LastCalibrationDate { get; private set; }

    /// <summary>
    /// Gets the calibration interval in days.
    /// </summary>
    public int CalibrationIntervalDays { get; private set; }

    /// <summary>
    /// Gets the sensor readings.
    /// </summary>
    public IReadOnlyCollection<SensorReading> Readings => _readings.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineSensor"/> class.
    /// </summary>
    /// <param name="machine">The machine this sensor belongs to.</param>
    /// <param name="sensor">The sensor being configured.</param>
    /// <param name="name">The display name for this configuration.</param>
    /// <param name="minValue">Minimum expected value.</param>
    /// <param name="maxValue">Maximum expected value.</param>
    public MachineSensor(
        Machine machine, 
        Sensor sensor, 
        string name,
        decimal minValue, 
        decimal maxValue)
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;
        
        Sensor = sensor ?? throw new ArgumentNullException(nameof(sensor));
        SensorRef = sensor.Id;
        
        SetName(name);
        SetOperatingRange(minValue, maxValue);
        
        // Set default thresholds (can be customized later)
        var range = maxValue - minValue;
        WarningLowThreshold = minValue + (range * 0.1m); // 10% from min
        WarningHighThreshold = maxValue - (range * 0.1m); // 10% from max
        
        IsActive = true;
        ConfiguredAt = DateTime.UtcNow;
        CalibrationIntervalDays = 90; // Default 3 months
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected MachineSensor() { }

    /// <summary>
    /// Sets the display name.
    /// </summary>
    /// <param name="name">The new name.</param>
    /// <exception cref="ArgumentException">Thrown when name is null or whitespace.</exception>
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Sensor name cannot be empty.", nameof(name));
            
        Name = name.Trim();
    }

    /// <summary>
    /// Sets the operating range for this sensor.
    /// </summary>
    /// <param name="minValue">Minimum value.</param>
    /// <param name="maxValue">Maximum value.</param>
    /// <exception cref="ArgumentException">Thrown when min is greater than or equal to max.</exception>
    public void SetOperatingRange(decimal minValue, decimal maxValue)
    {
        if (minValue >= maxValue)
            throw new ArgumentException("Minimum value must be less than maximum value.");
            
        MinValue = minValue;
        MaxValue = maxValue;
    }

    /// <summary>
    /// Sets the warning thresholds.
    /// </summary>
    /// <param name="lowThreshold">Low warning threshold.</param>
    /// <param name="highThreshold">High warning threshold.</param>
    /// <exception cref="ArgumentException">Thrown when thresholds are invalid.</exception>
    public void SetWarningThresholds(decimal lowThreshold, decimal highThreshold)
    {
        if (lowThreshold >= highThreshold)
            throw new ArgumentException("Low threshold must be less than high threshold.");
            
        if (lowThreshold < MinValue || highThreshold > MaxValue)
            throw new ArgumentException("Warning thresholds must be within operating range.");
            
        WarningLowThreshold = lowThreshold;
        WarningHighThreshold = highThreshold;
    }

    /// <summary>
    /// Sets the critical thresholds.
    /// </summary>
    /// <param name="lowThreshold">Critical low threshold.</param>
    /// <param name="highThreshold">Critical high threshold.</param>
    /// <exception cref="ArgumentException">Thrown when thresholds are invalid.</exception>
    public void SetCriticalThresholds(decimal? lowThreshold, decimal? highThreshold)
    {
        if (lowThreshold.HasValue && highThreshold.HasValue && lowThreshold >= highThreshold)
            throw new ArgumentException("Low threshold must be less than high threshold.");
            
        if ((lowThreshold.HasValue && lowThreshold < MinValue) || 
            (highThreshold.HasValue && highThreshold > MaxValue))
            throw new ArgumentException("Critical thresholds must be within operating range.");
            
        CriticalLowThreshold = lowThreshold;
        CriticalHighThreshold = highThreshold;
    }

    /// <summary>
    /// Sets the calibration interval.
    /// </summary>
    /// <param name="days">Interval in days.</param>
    /// <exception cref="ArgumentException">Thrown when days is less than or equal to 0.</exception>
    public void SetCalibrationInterval(int days)
    {
        if (days <= 0)
            throw new ArgumentException("Calibration interval must be greater than 0 days.", nameof(days));
            
        CalibrationIntervalDays = days;
    }

    /// <summary>
    /// Records a new reading from this sensor.
    /// </summary>
    /// <param name="reading">The sensor reading.</param>
    /// <returns>The threshold status of the reading.</returns>
    /// <exception cref="InvalidOperationException">Thrown when sensor is not active.</exception>
    public ThresholdStatus AddReading(SensorReading reading)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot add readings to an inactive sensor.");
            
        if (reading == null)
            throw new ArgumentNullException(nameof(reading));
            
        if (reading.SensorRef != SensorRef)
            throw new ArgumentException("Reading does not belong to this sensor.");
            
        _readings.Add(reading);
        
        // Check threshold status
        return EvaluateReading(reading.Value);
    }

    /// <summary>
    /// Evaluates a reading value against configured thresholds.
    /// </summary>
    /// <param name="value">The value to evaluate.</param>
    /// <returns>The threshold status.</returns>
    public ThresholdStatus EvaluateReading(decimal value)
    {
        if (CriticalLowThreshold.HasValue && value <= CriticalLowThreshold.Value)
            return ThresholdStatus.CriticalLow;
            
        if (CriticalHighThreshold.HasValue && value >= CriticalHighThreshold.Value)
            return ThresholdStatus.CriticalHigh;
            
        if (value <= WarningLowThreshold)
            return ThresholdStatus.WarningLow;
            
        if (value >= WarningHighThreshold)
            return ThresholdStatus.WarningHigh;
            
        return ThresholdStatus.Normal;
    }

    /// <summary>
    /// Marks the sensor as calibrated.
    /// </summary>
    /// <param name="calibrationDate">The calibration date (defaults to now).</param>
    public void MarkCalibrated(DateTime? calibrationDate = null)
    {
        LastCalibrationDate = calibrationDate ?? DateTime.UtcNow;
    }

    /// <summary>
    /// Checks if calibration is due.
    /// </summary>
    public bool IsCalibrationDue()
    {
        if (LastCalibrationDate == null)
            return true;
            
        var nextCalibrationDate = LastCalibrationDate.Value.AddDays(CalibrationIntervalDays);
        return DateTime.UtcNow >= nextCalibrationDate;
    }

    /// <summary>
    /// Activates this sensor.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Deactivates this sensor.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }

    /// <summary>
    /// Gets the latest reading value.
    /// </summary>
    public decimal? GetLatestReading()
    {
        return _readings.OrderByDescending(r => r.Timestamp).FirstOrDefault()?.Value;
    }

    /// <summary>
    /// Gets the average reading over a time period.
    /// </summary>
    /// <param name="since">Start time for average calculation.</param>
    public decimal? GetAverageReading(DateTime since)
    {
        var relevantReadings = _readings.Where(r => r.Timestamp >= since).ToList();
        return relevantReadings.Any() ? relevantReadings.Average(r => r.Value) : null;
    }

    /// <summary>
    /// Gets readings that are outside normal thresholds.
    /// </summary>
    public IEnumerable<SensorReading> GetAbnormalReadings()
    {
        return _readings.Where(r => EvaluateReading(r.Value) != ThresholdStatus.Normal);
    }
}

/// <summary>
/// Represents the status of a sensor reading relative to configured thresholds.
/// </summary>
public enum ThresholdStatus
{
    Normal,
    WarningLow,
    WarningHigh,
    CriticalLow,
    CriticalHigh
}
