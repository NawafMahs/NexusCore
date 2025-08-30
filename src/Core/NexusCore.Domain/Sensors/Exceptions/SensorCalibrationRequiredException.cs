using NexusCore.Domain.Common;

namespace NexusCore.Domain.Sensors.Exceptions;

/// <summary>
/// Exception thrown when a sensor requires calibration before use.
/// </summary>
public sealed class SensorCalibrationRequiredException : DomainException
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
    /// When the last calibration was performed.
    /// </summary>
    public DateTime? LastCalibrationDate { get; }

    /// <summary>
    /// The calibration interval in days.
    /// </summary>
    public int CalibrationIntervalDays { get; }

    /// <summary>
    /// How many days overdue for calibration.
    /// </summary>
    public int? DaysOverdue { get; }

    /// <summary>
    /// The attempted operation.
    /// </summary>
    public string? AttemptedOperation { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensorCalibrationRequiredException"/> class.
    /// </summary>
    public SensorCalibrationRequiredException(
        Guid sensorId,
        string sensorName,
        DateTime? lastCalibrationDate,
        int calibrationIntervalDays,
        string? attemptedOperation = null)
        : base(
            GetMessage(sensorName, lastCalibrationDate, calibrationIntervalDays, attemptedOperation),
            "SENSOR_CALIBRATION_REQUIRED")
    {
        SensorId = sensorId;
        SensorName = sensorName ?? throw new ArgumentNullException(nameof(sensorName));
        LastCalibrationDate = lastCalibrationDate;
        CalibrationIntervalDays = calibrationIntervalDays;
        AttemptedOperation = attemptedOperation;
        
        if (lastCalibrationDate.HasValue)
        {
            var daysSinceCalibration = (int)(DateTime.UtcNow - lastCalibrationDate.Value).TotalDays;
            if (daysSinceCalibration > calibrationIntervalDays)
            {
                DaysOverdue = daysSinceCalibration - calibrationIntervalDays;
            }
        }
        
        WithDetail("SensorId", sensorId)
            .WithDetail("SensorName", sensorName)
            .WithDetail("CalibrationInterval", calibrationIntervalDays);
        
        if (lastCalibrationDate.HasValue)
        {
            WithDetail("LastCalibration", lastCalibrationDate.Value.ToString("yyyy-MM-dd"));
        }
        
        if (DaysOverdue.HasValue)
        {
            WithDetail("DaysOverdue", DaysOverdue.Value);
        }
    }

    private static string GetMessage(
        string sensorName,
        DateTime? lastCalibrationDate,
        int calibrationIntervalDays,
        string? attemptedOperation)
    {
        var operation = string.IsNullOrEmpty(attemptedOperation) 
            ? "The requested operation" 
            : $"'{attemptedOperation}'";
            
        if (!lastCalibrationDate.HasValue)
        {
            return $"{operation} cannot be performed on sensor '{sensorName}' because it has never been calibrated.";
        }
        
        var daysSinceCalibration = (int)(DateTime.UtcNow - lastCalibrationDate.Value).TotalDays;
        var daysOverdue = daysSinceCalibration - calibrationIntervalDays;
        
        if (daysOverdue > 0)
        {
            return $"{operation} cannot be performed on sensor '{sensorName}' because calibration is overdue by {daysOverdue} day(s). " +
                   $"Last calibrated: {lastCalibrationDate.Value:yyyy-MM-dd}.";
        }
        
        return $"{operation} cannot be performed on sensor '{sensorName}' because calibration is required.";
    }
}


















