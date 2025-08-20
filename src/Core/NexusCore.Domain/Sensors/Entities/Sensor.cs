using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Machines.Entities;

namespace NexusCore.Domain.Sensors.Entities;

/// <summary>
/// Represents a physical sensor device that can take readings.
/// </summary>
public class Sensor : BaseEntity
{
    private readonly List<SensorReading> _readings = new();
    
    /// <summary>
    /// Gets the collection of machine sensors this sensor is associated with.
    /// </summary>
    public ICollection<MachineSensor> Machine { get; set; } = new List<MachineSensor>();
    /// <summary>
    /// Gets the type of sensor.
    /// </summary>
    public SensorTypeEnum SensorType { get; private set; }

    /// <summary>
    /// Gets the sensor name/identifier.
    /// </summary>
    public string Name { get; private set; } = default!;

    /// <summary>
    /// Gets the sensor description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the ModBus address for reading sensor data.
    /// </summary>
    public int ModBusAddress { get; private set; }

    /// <summary>
    /// Gets the measurement unit type for this sensor.
    /// </summary>
    public MeasurementUnitType UnitType { get; private set; }

    /// <summary>
    /// Gets the manufacturer of the sensor.
    /// </summary>
    public string? Manufacturer { get; private set; }

    /// <summary>
    /// Gets the model number of the sensor.
    /// </summary>
    public string? ModelNumber { get; private set; }

    /// <summary>
    /// Gets the serial number of the sensor.
    /// </summary>
    public string? SerialNumber { get; private set; }

    /// <summary>
    /// Gets whether this sensor is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets when this sensor was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets when this sensor was last calibrated.
    /// </summary>
    public DateTime? LastCalibratedAt { get; private set; }

    /// <summary>
    /// Gets who calibrated this sensor last.
    /// </summary>
    public string? LastCalibratedBy { get; private set; }

    /// <summary>
    /// Gets the calibration interval in days.
    /// </summary>
    public int CalibrationIntervalDays { get; private set; }

    /// <summary>
    /// Gets the sensor readings.
    /// </summary>
    public IReadOnlyCollection<SensorReading> Readings => _readings.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="Sensor"/> class.
    /// </summary>
    /// <param name="sensorType">The type of sensor.</param>
    /// <param name="name">The sensor name.</param>
    /// <param name="modBusAddress">The ModBus address.</param>
    /// <param name="unitType">The measurement unit type.</param>
    public Sensor(
        SensorTypeEnum sensorType,
        string name,
        int modBusAddress,
        MeasurementUnitType unitType)
    {
        SensorType = sensorType;
        SetName(name);
        SetModBusAddress(modBusAddress);
        UnitType = unitType;

        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        CalibrationIntervalDays = GetDefaultCalibrationInterval(sensorType);
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected Sensor() { }

    /// <summary>
    /// Sets the sensor name.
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
    /// Sets the sensor description.
    /// </summary>
    /// <param name="description">The description.</param>
    public void SetDescription(string? description)
    {
        Description = description?.Trim();
    }

    /// <summary>
    /// Sets the ModBus address.
    /// </summary>
    /// <param name="address">The ModBus address.</param>
    /// <exception cref="ArgumentException">Thrown when address is invalid.</exception>
    public void SetModBusAddress(int address)
    {
        if (address < 0 || address > 65535) // ModBus address range
            throw new ArgumentException("ModBus address must be between 0 and 65535.", nameof(address));

        ModBusAddress = address;
    }

    /// <summary>
    /// Sets the manufacturer information.
    /// </summary>
    /// <param name="manufacturer">The manufacturer name.</param>
    /// <param name="modelNumber">The model number.</param>
    /// <param name="serialNumber">The serial number.</param>
    public void SetManufacturerInfo(string? manufacturer, string? modelNumber, string? serialNumber)
    {
        Manufacturer = manufacturer?.Trim();
        ModelNumber = modelNumber?.Trim();
        SerialNumber = serialNumber?.Trim();
    }

    /// <summary>
    /// Sets the calibration interval.
    /// </summary>
    /// <param name="days">The interval in days.</param>
    /// <exception cref="ArgumentException">Thrown when days is invalid.</exception>
    public void SetCalibrationInterval(int days)
    {
        if (days <= 0)
            throw new ArgumentException("Calibration interval must be greater than 0 days.", nameof(days));

        CalibrationIntervalDays = days;
    }

    /// <summary>
    /// Records a new reading from this sensor.
    /// </summary>
    /// <param name="value">The reading value.</param>
    /// <param name="timestamp">The timestamp (defaults to now).</param>
    /// <returns>The created sensor reading.</returns>
    /// <exception cref="InvalidOperationException">Thrown when sensor is not active.</exception>
    public SensorReading RecordReading(decimal value, DateTime? timestamp = null)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot record readings for an inactive sensor.");

        var reading = new SensorReading(this, value, timestamp ?? DateTime.UtcNow);
        _readings.Add(reading);

        return reading;
    }

    /// <summary>
    /// Validates a reading value based on sensor type.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <returns>True if valid, false otherwise.</returns>
    public bool IsValidReading(decimal value)
    {
        return UnitType switch
        {
            MeasurementUnitType.Boolean => value == 0 || value == 1,
            MeasurementUnitType.Temperature => IsValidTemperatureReading(value),
            MeasurementUnitType.Percentage => value >= 0 && value <= 100,
            MeasurementUnitType.Pressure => value >= 0, // Pressure can't be negative
            MeasurementUnitType.Flow => value >= 0, // Flow can't be negative
            _ => true // Default to valid for unknown types
        };
    }

    /// <summary>
    /// Validates temperature reading based on sensor type.
    /// </summary>
    private bool IsValidTemperatureReading(decimal value)
    {
        // Different temperature sensors may have different valid ranges
        return SensorType switch
        {
            SensorTypeEnum.TankBottomTemp or SensorTypeEnum.TankWallTemp => value >= -50 && value <= 200,
            SensorTypeEnum.PumpTemp => value >= -20 && value <= 150,
            SensorTypeEnum.FountainTemp => value >= 0 && value <= 100,
            _ => value >= -273.15m && value <= 1000 // General temperature range
        };
    }

    /// <summary>
    /// Marks the sensor as calibrated.
    /// </summary>
    /// <param name="calibratedBy">Who performed the calibration.</param>
    /// <param name="calibrationDate">The calibration date (defaults to now).</param>
    /// <exception cref="ArgumentException">Thrown when calibratedBy is null or whitespace.</exception>
    public void MarkCalibrated(string calibratedBy, DateTime? calibrationDate = null)
    {
        if (string.IsNullOrWhiteSpace(calibratedBy))
            throw new ArgumentException("Calibrated by cannot be empty.", nameof(calibratedBy));

        LastCalibratedAt = calibrationDate ?? DateTime.UtcNow;
        LastCalibratedBy = calibratedBy.Trim();
    }

    /// <summary>
    /// Checks if calibration is due.
    /// </summary>
    public bool IsCalibrationDue()
    {
        if (LastCalibratedAt == null)
            return true;

        var nextCalibrationDate = LastCalibratedAt.Value.AddDays(CalibrationIntervalDays);
        return DateTime.UtcNow >= nextCalibrationDate;
    }

    /// <summary>
    /// Activates the sensor.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Deactivates the sensor.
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
    /// Gets the latest reading.
    /// </summary>
    public SensorReading? GetLatestReadingObject()
    {
        return _readings.OrderByDescending(r => r.Timestamp).FirstOrDefault();
    }

    /// <summary>
    /// Gets readings within a time range.
    /// </summary>
    /// <param name="from">Start time.</param>
    /// <param name="to">End time.</param>
    public IEnumerable<SensorReading> GetReadingsInRange(DateTime from, DateTime to)
    {
        return _readings.Where(r => r.Timestamp >= from && r.Timestamp <= to)
                       .OrderBy(r => r.Timestamp);
    }

    /// <summary>
    /// Gets the average reading over a time period.
    /// </summary>
    /// <param name="since">Start time.</param>
    public decimal? GetAverageReading(DateTime since)
    {
        var relevantReadings = _readings.Where(r => r.Timestamp >= since).ToList();
        return relevantReadings.Any() ? relevantReadings.Average(r => r.Value) : null;
    }

    /// <summary>
    /// Gets the min and max readings over a time period.
    /// </summary>
    /// <param name="since">Start time.</param>
    public (decimal? Min, decimal? Max) GetReadingRange(DateTime since)
    {
        var relevantReadings = _readings.Where(r => r.Timestamp >= since).ToList();

        if (!relevantReadings.Any())
            return (null, null);

        return (relevantReadings.Min(r => r.Value), relevantReadings.Max(r => r.Value));
    }

    /// <summary>
    /// Removes old readings to manage memory.
    /// </summary>
    /// <param name="olderThan">Remove readings older than this date.</param>
    /// <returns>Number of readings removed.</returns>
    public int PurgeOldReadings(DateTime olderThan)
    {
        var toRemove = _readings.Where(r => r.Timestamp < olderThan).ToList();
        foreach (var reading in toRemove)
        {
            _readings.Remove(reading);
        }
        return toRemove.Count;
    }

    /// <summary>
    /// Gets the default calibration interval based on sensor type.
    /// </summary>
    private static int GetDefaultCalibrationInterval(SensorTypeEnum sensorType)
    {
        return sensorType switch
        {
            SensorTypeEnum.TankBottomTemp or SensorTypeEnum.TankWallTemp or
            SensorTypeEnum.PumpTemp or SensorTypeEnum.FountainTemp => 90, // 3 months for temperature sensors
            SensorTypeEnum.Pedal or SensorTypeEnum.CoverSensor or
            SensorTypeEnum.EmergencyStop => 180, // 6 months for digital sensors
            _ => 90 // Default 3 months
        };
    }

    /// <summary>
    /// Gets a display-friendly sensor type name.
    /// </summary>
    public string GetSensorTypeDisplayName()
    {
        return SensorType switch
        {
            SensorTypeEnum.TankBottomTemp => "Tank Bottom Temperature",
            SensorTypeEnum.TankWallTemp => "Tank Wall Temperature",
            SensorTypeEnum.PumpTemp => "Pump Temperature",
            SensorTypeEnum.FountainTemp => "Fountain Temperature",
            SensorTypeEnum.Pedal => "Pedal Sensor",
            SensorTypeEnum.CoverSensor => "Cover Sensor",
            SensorTypeEnum.EmergencyStop => "Emergency Stop",
            _ => SensorType.ToString()
        };
    }
}
