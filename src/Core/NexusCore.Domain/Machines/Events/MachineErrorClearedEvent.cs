using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Events;

/// <summary>
/// Event raised when an error is cleared on a machine.
/// </summary>
public sealed class MachineErrorClearedEvent : DomainEvent
{
    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The technician who cleared the error.
    /// </summary>
    public string Technician { get; }

    /// <summary>
    /// The resolution description.
    /// </summary>
    public string Resolution { get; }

    /// <summary>
    /// When the error originally occurred.
    /// </summary>
    public DateTime ErrorOccurredAt { get; }

    /// <summary>
    /// The total downtime in hours.
    /// </summary>
    public decimal DowntimeHours { get; }

    /// <summary>
    /// The original error code (if any).
    /// </summary>
    public string? ErrorCode { get; }

    /// <summary>
    /// Actions taken to resolve the error.
    /// </summary>
    public List<string> ActionsTaken { get; }

    /// <summary>
    /// Parts replaced to fix the error.
    /// </summary>
    public List<string> PartsReplaced { get; }

    /// <summary>
    /// Whether the fix is permanent or temporary.
    /// </summary>
    public bool IsPermanentFix { get; }

    /// <summary>
    /// Follow-up actions required.
    /// </summary>
    public string? FollowUpRequired { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineErrorClearedEvent"/> class.
    /// </summary>
    public MachineErrorClearedEvent(
        Guid machineId,
        string serialNumber,
        string technician,
        string resolution,
        DateTime errorOccurredAt,
        string? errorCode = null,
        bool isPermanentFix = true,
        string? followUpRequired = null)
        : base(machineId, "Machine")
    {
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        Technician = technician ?? throw new ArgumentNullException(nameof(technician));
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        ErrorOccurredAt = errorOccurredAt;
        DowntimeHours = (decimal)(DateTime.UtcNow - errorOccurredAt).TotalHours;
        ErrorCode = errorCode;
        IsPermanentFix = isPermanentFix;
        FollowUpRequired = followUpRequired;
        ActionsTaken = new List<string>();
        PartsReplaced = new List<string>();
        
        SetTriggeredBy(technician);
        AddMetadata("DowntimeHours", DowntimeHours);
        AddMetadata("PermanentFix", isPermanentFix);
    }

    /// <summary>
    /// Adds an action taken to resolve the error.
    /// </summary>
    /// <param name="action">The action description.</param>
    /// <returns>The event for fluent configuration.</returns>
    public MachineErrorClearedEvent AddActionTaken(string action)
    {
        if (!string.IsNullOrWhiteSpace(action))
        {
            ActionsTaken.Add(action);
        }
        return this;
    }

    /// <summary>
    /// Adds a part that was replaced.
    /// </summary>
    /// <param name="partName">The part name or description.</param>
    /// <returns>The event for fluent configuration.</returns>
    public MachineErrorClearedEvent AddPartReplaced(string partName)
    {
        if (!string.IsNullOrWhiteSpace(partName))
        {
            PartsReplaced.Add(partName);
        }
        return this;
    }
}

