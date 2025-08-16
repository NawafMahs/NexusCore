using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Events;

/// <summary>
/// Event raised when an error is reported on a machine.
/// </summary>
public sealed class MachineErrorReportedEvent : DomainEvent
{
    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The error description.
    /// </summary>
    public string ErrorDescription { get; }

    /// <summary>
    /// The error code (if applicable).
    /// </summary>
    public string? ErrorCode { get; }

    /// <summary>
    /// Who or what detected the error.
    /// </summary>
    public string DetectedBy { get; }

    /// <summary>
    /// The severity level of the error.
    /// </summary>
    public string Severity { get; }

    /// <summary>
    /// The previous status before the error.
    /// </summary>
    public string PreviousStatus { get; }

    /// <summary>
    /// Whether production was stopped due to this error.
    /// </summary>
    public bool ProductionWasStopped { get; }

    /// <summary>
    /// The batch number if production was active.
    /// </summary>
    public string? AffectedBatchNumber { get; }

    /// <summary>
    /// Recommended action to resolve the error.
    /// </summary>
    public string? RecommendedAction { get; }

    /// <summary>
    /// Whether this error requires immediate attention.
    /// </summary>
    public bool RequiresImmediateAttention { get; }

    /// <summary>
    /// Related sensor ID if the error is sensor-related.
    /// </summary>
    public Guid? RelatedSensorId { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineErrorReportedEvent"/> class.
    /// </summary>
    public MachineErrorReportedEvent(
        Guid machineId,
        string serialNumber,
        string errorDescription,
        string? errorCode,
        string detectedBy,
        string severity,
        string previousStatus,
        bool productionWasStopped,
        string? affectedBatchNumber = null,
        string? recommendedAction = null,
        bool requiresImmediateAttention = true,
        Guid? relatedSensorId = null)
        : base(machineId, "Machine")
    {
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        ErrorDescription = errorDescription ?? throw new ArgumentNullException(nameof(errorDescription));
        ErrorCode = errorCode;
        DetectedBy = detectedBy ?? throw new ArgumentNullException(nameof(detectedBy));
        Severity = severity ?? throw new ArgumentNullException(nameof(severity));
        PreviousStatus = previousStatus ?? throw new ArgumentNullException(nameof(previousStatus));
        ProductionWasStopped = productionWasStopped;
        AffectedBatchNumber = affectedBatchNumber;
        RecommendedAction = recommendedAction;
        RequiresImmediateAttention = requiresImmediateAttention;
        RelatedSensorId = relatedSensorId;
        
        SetTriggeredBy(detectedBy);
        AddMetadata("Severity", severity);
        AddMetadata("RequiresAttention", requiresImmediateAttention);
        
        if (!string.IsNullOrEmpty(errorCode))
        {
            AddMetadata("ErrorCode", errorCode);
        }
    }
}

