using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.ValuesObject;
using System.Text.Json;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents an operation log entry for a machine, tracking events and activities.
/// </summary>
public class MachineOperationLog : BaseEntity
{
    /// <summary>
    /// Gets the reference to the machine this log belongs to.
    /// </summary>
    public Guid MachineRef { get; private set; }
  //  public Guid RecipeRef { get; set; }
    /// <summary>
    /// Gets the machine this log belongs to.
    /// </summary>
    public Machine Machine { get; private set; } = default!;
    //public Recipe Recipe { get; set; } = default!;

    /// <summary>
    /// Gets the event type that occurred.
    /// </summary>
    public EventTypeEnum EventType { get; private set; }

    /// <summary>
    /// Gets the description of the event.
    /// </summary>
    public string Description { get; private set; } = default!;

    /// <summary>
    /// Gets when this event occurred.
    /// </summary>
    public DateTime LogTime { get; private set; }

    /// <summary>
    /// Gets the severity level of this event.
    /// </summary>
    public SeverityLevelEnum Severity { get; private set; }

    /// <summary>
    /// Gets the user or system component that triggered this event.
    /// </summary>
    public string TriggeredBy { get; private set; } = default!;

    /// <summary>
    /// Gets additional event data.
    /// </summary>
    public EventData? AdditionalData { get; private set; }

    /// <summary>
    /// Gets whether this log entry has been acknowledged by an operator.
    /// </summary>
    public bool IsAcknowledged { get; private set; }

    /// <summary>
    /// Gets when this log was acknowledged (if applicable).
    /// </summary>
    public DateTime? AcknowledgedAt { get; private set; }

    /// <summary>
    /// Gets who acknowledged this log (if applicable).
    /// </summary>
    public string? AcknowledgedBy { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineOperationLog"/> class.
    /// </summary>
    /// <param name="machine">The machine this log belongs to.</param>
    /// <param name="eventType">The type of event.</param>
    /// <param name="description">The event description.</param>
    /// <param name="triggeredBy">Who or what triggered this event.</param>
    /// <param name="severity">The severity level.</param>
    public MachineOperationLog(
        Machine machine,
        EventTypeEnum eventType,
        string description,
        string triggeredBy,
        SeverityLevelEnum severity = SeverityLevelEnum.Info)
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;
        EventType = eventType;
        SetDescription(description);
        TriggeredBy = triggeredBy ?? throw new ArgumentNullException(nameof(triggeredBy));
        Severity = severity;
        LogTime = DateTime.UtcNow;
        IsAcknowledged = false;
    }

    /// <summary>
    /// Convenience constructor for simple logging without strong event typing.
    /// </summary>
    /// <param name="machine">The machine this log belongs to.</param>
    /// <param name="eventTypeString">The event type as string.</param>
    /// <param name="description">The event description.</param>
    /// <param name="severityString">The severity as string.</param>
    public MachineOperationLog(
        Machine machine,
        string eventTypeString,
        string description,
        string severityString = "Info")
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;

        // Try to parse event type, default to SystemError if unknown
        EventType = Enum.TryParse<EventTypeEnum>(eventTypeString, true, out var eventType)
            ? eventType
            : EventTypeEnum.SystemError;

        SetDescription(description);
        TriggeredBy = eventTypeString ?? "System";

        // Try to parse severity, default to Info if unknown
        Severity = Enum.TryParse<SeverityLevelEnum>(severityString, true, out var severity)
            ? severity
            : SeverityLevelEnum.Info;

        LogTime = DateTime.UtcNow;
        IsAcknowledged = false;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected MachineOperationLog() { }

    /// <summary>
    /// Factory method to create an error log.
    /// </summary>
    public static MachineOperationLog CreateError(
        Machine machine,
        EventTypeEnum eventType,
        string description,
        string triggeredBy,
        string? errorCode = null)
    {
        var log = new MachineOperationLog(machine, eventType, description, triggeredBy, SeverityLevelEnum.Error);

        if (!string.IsNullOrEmpty(errorCode))
        {
            log.SetPumpErrorData(errorCode);
        }

        return log;
    }

    /// <summary>
    /// Factory method to create a maintenance log.
    /// </summary>
    public static MachineOperationLog CreateMaintenanceLog(
        Machine machine,
        string description,
        string technician,
        bool isStart)
    {
        var eventType = isStart ? EventTypeEnum.MaintenanceStart : EventTypeEnum.MaintenanceComplete;
        return new MachineOperationLog(machine, eventType, description, technician, SeverityLevelEnum.Info);
    }

    /// <summary>
    /// Factory method to create a production log.
    /// </summary>
    public static MachineOperationLog CreateProductionLog(
        Machine machine,
        Guid recipeId,
        string batchNumber,
        bool isStart)
    {
        var eventType = isStart ? EventTypeEnum.BatchStart : EventTypeEnum.BatchComplete;
        var description = isStart
            ? $"Started batch {batchNumber}"
            : $"Completed batch {batchNumber}";

        var log = new MachineOperationLog(machine, eventType, description, "Production", SeverityLevelEnum.Info);
        log.SetRecipeData(recipeId, batchNumber);

        return log;
    }

    /// <summary>
    /// Sets the description.
    /// </summary>
    private void SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty.", nameof(description));

        Description = description.Trim();
    }

    /// <summary>
    /// Acknowledges this log entry.
    /// </summary>
    /// <param name="acknowledgedBy">The person acknowledging.</param>
    /// <exception cref="InvalidOperationException">Thrown if already acknowledged.</exception>
    public void Acknowledge(string acknowledgedBy)
    {
        if (IsAcknowledged)
            throw new InvalidOperationException("This log entry has already been acknowledged.");

        if (string.IsNullOrWhiteSpace(acknowledgedBy))
            throw new ArgumentException("Acknowledged by cannot be empty.", nameof(acknowledgedBy));

        IsAcknowledged = true;
        AcknowledgedAt = DateTime.UtcNow;
        AcknowledgedBy = acknowledgedBy.Trim();
    }

    /// <summary>
    /// Sets pump-related error data.
    /// </summary>
    public void SetPumpErrorData(string errorCode, string? recommendedAction = null)
    {
        var pumpData = new PumpEventData
        {
            Component = "Pump",
            Action = "Error",
            ErrorCode = errorCode,
            MaintenanceRequired = Severity >= SeverityLevelEnum.Error,
            RecommendedAction = recommendedAction
        };

        AdditionalData = new EventData
        {
            EventDataType = ValuesObject.EventDataType.Pump,
            CustomData = JsonSerializer.Serialize(pumpData)
        };
    }

    /// <summary>
    /// Sets recipe-related data.
    /// </summary>
    public void SetRecipeData(Guid recipeId, string batchNumber, decimal? targetTemp = null)
    {
        AdditionalData = new EventData
        {
            RecipeRef = (int)recipeId.GetHashCode(), // Note: This should be properly handled with actual recipe ID
            EventDataType = ValuesObject.EventDataType.Recipe,
            Temperature = targetTemp.HasValue ? Temperature.FromCelsius(targetTemp.Value) : null
        };

        var recipeData = new RecipeEventData
        {
            Action = EventType.ToString(),
            BatchNumber = batchNumber,
            TargetTemperature = targetTemp ?? 0
        };

        AdditionalData.CustomData = JsonSerializer.Serialize(recipeData);
    }

    /// <summary>
    /// Sets sensor-related data.
    /// </summary>
    public void SetSensorData(string sensorId, SensorTypeEnum sensorType, string status)
    {
        var sensorData = new SensorEventData
        {
            SensorId = sensorId,
            SensorType = sensorType.ToString(),
            Status = status,
            ReadingQuality = Severity <= SeverityLevelEnum.Warning ? "Good" : "Poor"
        };

        AdditionalData = new EventData
        {
            EventDataType = ValuesObject.EventDataType.Sensor,
            CustomData = JsonSerializer.Serialize(sensorData)
        };
    }

    /// <summary>
    /// Checks if this log requires immediate attention.
    /// </summary>
    public bool RequiresImmediateAttention()
    {
        return Severity >= SeverityLevelEnum.Error && !IsAcknowledged;
    }

    /// <summary>
    /// Gets a formatted display string for this log entry.
    /// </summary>
    public string GetFormattedLog()
    {
        var ackStatus = IsAcknowledged ? $" [ACK by {AcknowledgedBy} at {AcknowledgedAt:yyyy-MM-dd HH:mm:ss}]" : "";
        return $"[{LogTime:yyyy-MM-dd HH:mm:ss}] [{Severity}] [{EventType}] {Description} - {TriggeredBy}{ackStatus}";
    }
}