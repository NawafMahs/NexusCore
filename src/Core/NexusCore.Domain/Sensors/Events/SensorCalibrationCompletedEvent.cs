using NexusCore.Domain.Common;

namespace NexusCore.Domain.Sensors.Events;

/// <summary>
/// Event raised when sensor calibration is completed.
/// </summary>
public sealed class SensorCalibrationCompletedEvent : DomainEvent
{
    /// <summary>
    /// The sensor name.
    /// </summary>
    public string SensorName { get; }

    /// <summary>
    /// The sensor type.
    /// </summary>
    public string SensorType { get; }

    /// <summary>
    /// Who calibrated the sensor.
    /// </summary>
    public string CalibratedBy { get; }

    /// <summary>
    /// The previous calibration date (if any).
    /// </summary>
    public DateTime? PreviousCalibrationDate { get; }

    /// <summary>
    /// Days since last calibration.
    /// </summary>
    public int? DaysSinceLastCalibration { get; }

    /// <summary>
    /// The calibration interval in days.
    /// </summary>
    public int CalibrationIntervalDays { get; }

    /// <summary>
    /// The next scheduled calibration date.
    /// </summary>
    public DateTime NextCalibrationDue { get; }

    /// <summary>
    /// Calibration results/adjustments.
    /// </summary>
    public CalibrationResult Result { get; }

    /// <summary>
    /// The machine this sensor is attached to (if any).
    /// </summary>
    public Guid? MachineId { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorCalibrationCompletedEvent"/> class.
    /// </summary>
    public SensorCalibrationCompletedEvent(
        Guid sensorId,
        string sensorName,
        string sensorType,
        string calibratedBy,
        DateTime? previousCalibrationDate,
        int calibrationIntervalDays,
        CalibrationResult result,
        Guid? machineId = null)
        : base(sensorId, "Sensor")
    {
        SensorName = sensorName ?? throw new ArgumentNullException(nameof(sensorName));
        SensorType = sensorType ?? throw new ArgumentNullException(nameof(sensorType));
        CalibratedBy = calibratedBy ?? throw new ArgumentNullException(nameof(calibratedBy));
        PreviousCalibrationDate = previousCalibrationDate;
        CalibrationIntervalDays = calibrationIntervalDays;
        Result = result ?? throw new ArgumentNullException(nameof(result));
        MachineId = machineId;
        
        if (previousCalibrationDate.HasValue)
        {
            DaysSinceLastCalibration = (int)(DateTime.UtcNow - previousCalibrationDate.Value).TotalDays;
        }
        
        NextCalibrationDue = DateTime.UtcNow.AddDays(calibrationIntervalDays);
        
        SetTriggeredBy(calibratedBy);
        AddMetadata("CalibrationInterval", calibrationIntervalDays);
        
        if (machineId.HasValue)
        {
            AddMetadata("MachineId", machineId.Value);
        }
    }

    /// <summary>
    /// Represents calibration results.
    /// </summary>
    public class CalibrationResult
    {
        /// <summary>
        /// Whether calibration was successful.
        /// </summary>
        public bool IsSuccessful { get; set; }

        /// <summary>
        /// Offset adjustment applied.
        /// </summary>
        public decimal? OffsetAdjustment { get; set; }

        /// <summary>
        /// Scale factor adjustment applied.
        /// </summary>
        public decimal? ScaleFactorAdjustment { get; set; }

        /// <summary>
        /// Calibration notes.
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// Test readings taken during calibration.
        /// </summary>
        public List<TestReading> TestReadings { get; set; } = new();
    }

    /// <summary>
    /// Represents a test reading during calibration.
    /// </summary>
    public class TestReading
    {
        public decimal ReferenceValue { get; set; }
        public decimal MeasuredValue { get; set; }
        public decimal Deviation { get; set; }
        public bool WithinTolerance { get; set; }
    }
}

