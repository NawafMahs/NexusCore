using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Machines.Queries;

/// <summary>
/// Query to retrieve comprehensive heating system data from a specific machine.
/// </summary>
public sealed class GetMachineHeatingDataQuery : IRequest<Result<MachineHeatingDataResponse>>
{
    /// <summary>
    /// The ID of the machine to retrieve heating data from.
    /// </summary>
    public Guid MachineId { get; set; }

    /// <summary>
    /// The user requesting the heating data.
    /// </summary>
    public string RequestedBy { get; set; } = string.Empty;

    /// <summary>
    /// Whether to include historical heating data.
    /// </summary>
    public bool IncludeHistoricalData { get; set; } = false;

    /// <summary>
    /// Time range for historical data (in hours). Default: 24 hours.
    /// </summary>
    public int HistoricalDataHours { get; set; } = 24;

    /// <summary>
    /// Optional timeout in seconds for the operation (default: 30 seconds).
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;
}

/// <summary>
/// Response containing comprehensive heating system data from a machine.
/// </summary>
public sealed class MachineHeatingDataResponse
{
    /// <summary>
    /// The ID of the machine.
    /// </summary>
    public Guid MachineId { get; set; }

    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string MachineSerialNumber { get; set; } = string.Empty;

    /// <summary>
    /// The user who requested the data.
    /// </summary>
    public string RequestedBy { get; set; } = string.Empty;

    /// <summary>
    /// When the data was retrieved.
    /// </summary>
    public DateTime RetrievedAt { get; set; }

    /// <summary>
    /// Current heating system status.
    /// </summary>
    public HeatingSystemStatus CurrentStatus { get; set; } = new();

    /// <summary>
    /// Current temperature readings from all heating sensors.
    /// </summary>
    public List<TemperatureReading> CurrentTemperatures { get; set; } = new();

    /// <summary>
    /// Heating element status information.
    /// </summary>
    public List<HeatingElementStatus> HeatingElements { get; set; } = new();

    /// <summary>
    /// Target vs actual temperature comparisons.
    /// </summary>
    public List<TemperatureComparison> TemperatureComparisons { get; set; } = new();

    /// <summary>
    /// Historical heating data (if requested).
    /// </summary>
    public List<HistoricalHeatingData> HistoricalData { get; set; } = new();

    /// <summary>
    /// Any heating system alerts or warnings.
    /// </summary>
    public List<HeatingAlert> Alerts { get; set; } = new();

    /// <summary>
    /// Whether the data retrieval was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Error message if the retrieval failed.
    /// </summary>
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Overall heating system status.
/// </summary>
public sealed class HeatingSystemStatus
{
    /// <summary>
    /// Overall system status (Active, Inactive, Error, Maintenance).
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Whether the heating system is currently enabled.
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Current power consumption in watts.
    /// </summary>
    public decimal PowerConsumption { get; set; }

    /// <summary>
    /// System efficiency percentage.
    /// </summary>
    public decimal Efficiency { get; set; }

    /// <summary>
    /// Last maintenance date.
    /// </summary>
    public DateTime? LastMaintenanceDate { get; set; }

    /// <summary>
    /// Next scheduled maintenance date.
    /// </summary>
    public DateTime? NextMaintenanceDate { get; set; }
}

/// <summary>
/// Temperature reading from a specific sensor.
/// </summary>
public sealed class TemperatureReading
{
    /// <summary>
    /// Sensor identifier.
    /// </summary>
    public string SensorId { get; set; } = string.Empty;

    /// <summary>
    /// Sensor name/description.
    /// </summary>
    public string SensorName { get; set; } = string.Empty;

    /// <summary>
    /// Current temperature value in Celsius.
    /// </summary>
    public decimal Temperature { get; set; }

    /// <summary>
    /// Temperature unit (C, F, K).
    /// </summary>
    public string Unit { get; set; } = "C";

    /// <summary>
    /// When the reading was taken.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Quality of the reading (Good, Poor, Error).
    /// </summary>
    public string Quality { get; set; } = string.Empty;

    /// <summary>
    /// Sensor location/zone.
    /// </summary>
    public string Location { get; set; } = string.Empty;
}

/// <summary>
/// Status of a heating element.
/// </summary>
public sealed class HeatingElementStatus
{
    /// <summary>
    /// Heating element identifier.
    /// </summary>
    public string ElementId { get; set; } = string.Empty;

    /// <summary>
    /// Element name/description.
    /// </summary>
    public string ElementName { get; set; } = string.Empty;

    /// <summary>
    /// Whether the element is currently active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Current power output percentage (0-100).
    /// </summary>
    public decimal PowerOutput { get; set; }

    /// <summary>
    /// Element temperature in Celsius.
    /// </summary>
    public decimal Temperature { get; set; }

    /// <summary>
    /// Maximum rated temperature.
    /// </summary>
    public decimal MaxTemperature { get; set; }

    /// <summary>
    /// Current draw in amperes.
    /// </summary>
    public decimal CurrentDraw { get; set; }

    /// <summary>
    /// Element status (Normal, Warning, Error, Offline).
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Last status update time.
    /// </summary>
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// Comparison between target and actual temperatures.
/// </summary>
public sealed class TemperatureComparison
{
    /// <summary>
    /// Zone or area identifier.
    /// </summary>
    public string Zone { get; set; } = string.Empty;

    /// <summary>
    /// Target temperature in Celsius.
    /// </summary>
    public decimal TargetTemperature { get; set; }

    /// <summary>
    /// Actual temperature in Celsius.
    /// </summary>
    public decimal ActualTemperature { get; set; }

    /// <summary>
    /// Temperature difference (actual - target).
    /// </summary>
    public decimal Variance { get; set; }

    /// <summary>
    /// Variance percentage.
    /// </summary>
    public decimal VariancePercentage { get; set; }

    /// <summary>
    /// Whether the temperature is within acceptable range.
    /// </summary>
    public bool IsWithinRange { get; set; }

    /// <summary>
    /// Acceptable variance range (+/-).
    /// </summary>
    public decimal AcceptableVariance { get; set; }
}

/// <summary>
/// Historical heating data point.
/// </summary>
public sealed class HistoricalHeatingData
{
    /// <summary>
    /// Timestamp of the data point.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Temperature readings at this time.
    /// </summary>
    public Dictionary<string, decimal> Temperatures { get; set; } = new();

    /// <summary>
    /// Power consumption at this time.
    /// </summary>
    public decimal PowerConsumption { get; set; }

    /// <summary>
    /// System efficiency at this time.
    /// </summary>
    public decimal Efficiency { get; set; }
}

/// <summary>
/// Heating system alert or warning.
/// </summary>
public sealed class HeatingAlert
{
    /// <summary>
    /// Alert identifier.
    /// </summary>
    public string AlertId { get; set; } = string.Empty;

    /// <summary>
    /// Alert type (Temperature, Power, Element, System).
    /// </summary>
    public string AlertType { get; set; } = string.Empty;

    /// <summary>
    /// Severity level (Info, Warning, Error, Critical).
    /// </summary>
    public string Severity { get; set; } = string.Empty;

    /// <summary>
    /// Alert message.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// When the alert was triggered.
    /// </summary>
    public DateTime TriggeredAt { get; set; }

    /// <summary>
    /// Whether the alert is still active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Related sensor or component.
    /// </summary>
    public string? RelatedComponent { get; set; }
}
