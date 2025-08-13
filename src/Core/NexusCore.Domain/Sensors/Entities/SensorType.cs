using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Sensors.Entities;

/// <summary>
/// Represents a type/category of sensors with shared characteristics.
/// </summary>
public class SensorType : BaseEntity
{
    private readonly List<Sensor> _sensors = new();

    /// <summary>
    /// Gets the sensor type name.
    /// </summary>
    public string Name { get; private set; } = default!;

    /// <summary>
    /// Gets the sensor type description.
    /// </summary>
    public string Description { get; private set; } = default!;

    /// <summary>
    /// Gets the measurement unit type for this sensor type.
    /// </summary>
    public MeasurementUnitType UnitType { get; private set; }

    /// <summary>
    /// Gets the default minimum value for sensors of this type.
    /// </summary>
    public decimal? DefaultMinValue { get; private set; }

    /// <summary>
    /// Gets the default maximum value for sensors of this type.
    /// </summary>
    public decimal? DefaultMaxValue { get; private set; }

    /// <summary>
    /// Gets the default calibration interval in days.
    /// </summary>
    public int DefaultCalibrationIntervalDays { get; private set; }

    /// <summary>
    /// Gets whether this sensor type is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets when this sensor type was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the sensors of this type.
    /// </summary>
    public IReadOnlyCollection<Sensor> Sensors => _sensors.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorType"/> class.
    /// </summary>
    /// <param name="name">The sensor type name.</param>
    /// <param name="description">The sensor type description.</param>
    /// <param name="unitType">The measurement unit type.</param>
    public SensorType(string name, string description, MeasurementUnitType unitType)
    {
        SetName(name);
        SetDescription(description);
        UnitType = unitType;
        
        // Set defaults based on unit type
        SetDefaultsForUnitType(unitType);
        
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected SensorType() { }

    /// <summary>
    /// Sets the sensor type name.
    /// </summary>
    /// <param name="name">The new name.</param>
    /// <exception cref="ArgumentException">Thrown when name is null or whitespace.</exception>
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Sensor type name cannot be empty.", nameof(name));
            
        Name = name.Trim();
    }

    /// <summary>
    /// Sets the sensor type description.
    /// </summary>
    /// <param name="description">The new description.</param>
    /// <exception cref="ArgumentException">Thrown when description is null or whitespace.</exception>
    public void SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Sensor type description cannot be empty.", nameof(description));
            
        Description = description.Trim();
    }

    /// <summary>
    /// Sets the default value range for sensors of this type.
    /// </summary>
    /// <param name="minValue">Default minimum value.</param>
    /// <param name="maxValue">Default maximum value.</param>
    /// <exception cref="ArgumentException">Thrown when min is greater than max.</exception>
    public void SetDefaultValueRange(decimal? minValue, decimal? maxValue)
    {
        if (minValue.HasValue && maxValue.HasValue && minValue.Value >= maxValue.Value)
            throw new ArgumentException("Minimum value must be less than maximum value.");
            
        DefaultMinValue = minValue;
        DefaultMaxValue = maxValue;
    }

    /// <summary>
    /// Sets the default calibration interval.
    /// </summary>
    /// <param name="days">The interval in days.</param>
    /// <exception cref="ArgumentException">Thrown when days is invalid.</exception>
    public void SetDefaultCalibrationInterval(int days)
    {
        if (days <= 0)
            throw new ArgumentException("Calibration interval must be greater than 0 days.", nameof(days));
            
        DefaultCalibrationIntervalDays = days;
    }

    /// <summary>
    /// Registers a sensor of this type.
    /// </summary>
    /// <param name="sensor">The sensor to register.</param>
    internal void RegisterSensor(Sensor sensor)
    {
        if (sensor == null) throw new ArgumentNullException(nameof(sensor));
        if (!_sensors.Contains(sensor))
        {
            _sensors.Add(sensor);
        }
    }

    /// <summary>
    /// Unregisters a sensor from this type.
    /// </summary>
    /// <param name="sensor">The sensor to unregister.</param>
    internal void UnregisterSensor(Sensor sensor)
    {
        if (sensor == null) throw new ArgumentNullException(nameof(sensor));
        _sensors.Remove(sensor);
    }

    /// <summary>
    /// Activates this sensor type.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Deactivates this sensor type.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when active sensors exist.</exception>
    public void Deactivate()
    {
        if (_sensors.Any(s => s.IsActive))
            throw new InvalidOperationException("Cannot deactivate sensor type with active sensors.");
            
        IsActive = false;
    }

    /// <summary>
    /// Gets the count of active sensors of this type.
    /// </summary>
    public int GetActiveSensorCount()
    {
        return _sensors.Count(s => s.IsActive);
    }

    /// <summary>
    /// Gets sensors that need calibration.
    /// </summary>
    public IEnumerable<Sensor> GetSensorsRequiringCalibration()
    {
        return _sensors.Where(s => s.IsActive && s.IsCalibrationDue());
    }

    /// <summary>
    /// Sets default values based on unit type.
    /// </summary>
    private void SetDefaultsForUnitType(MeasurementUnitType unitType)
    {
        switch (unitType)
        {
            case MeasurementUnitType.Temperature:
                DefaultMinValue = -50;
                DefaultMaxValue = 200;
                DefaultCalibrationIntervalDays = 90; // 3 months
                break;
                
            case MeasurementUnitType.Boolean:
                DefaultMinValue = 0;
                DefaultMaxValue = 1;
                DefaultCalibrationIntervalDays = 180; // 6 months
                break;
                
            case MeasurementUnitType.Percentage:
                DefaultMinValue = 0;
                DefaultMaxValue = 100;
                DefaultCalibrationIntervalDays = 120; // 4 months
                break;
                
            case MeasurementUnitType.Pressure:
                DefaultMinValue = 0;
                DefaultMaxValue = 10; // 10 bar default
                DefaultCalibrationIntervalDays = 60; // 2 months
                break;
                
            case MeasurementUnitType.Flow:
                DefaultMinValue = 0;
                DefaultMaxValue = 100; // 100 L/min default
                DefaultCalibrationIntervalDays = 90; // 3 months
                break;
                
            default:
                DefaultCalibrationIntervalDays = 90; // Default 3 months
                break;
        }
    }

    /// <summary>
    /// Creates a pre-configured sensor type for temperature sensors.
    /// </summary>
    public static SensorType CreateTemperatureSensorType(string name, string description)
    {
        var sensorType = new SensorType(name, description, MeasurementUnitType.Temperature);
        sensorType.SetDefaultValueRange(-50, 200);
        sensorType.SetDefaultCalibrationInterval(90);
        return sensorType;
    }

    /// <summary>
    /// Creates a pre-configured sensor type for digital/boolean sensors.
    /// </summary>
    public static SensorType CreateDigitalSensorType(string name, string description)
    {
        var sensorType = new SensorType(name, description, MeasurementUnitType.Boolean);
        sensorType.SetDefaultValueRange(0, 1);
        sensorType.SetDefaultCalibrationInterval(180);
        return sensorType;
    }
}
