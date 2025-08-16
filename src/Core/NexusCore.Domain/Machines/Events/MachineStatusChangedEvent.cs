using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Events;

/// <summary>
/// Event raised when a machine status changes.
/// </summary>
public sealed class MachineStatusChangedEvent : DomainEvent
{
    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The previous status name.
    /// </summary>
    public string FromStatus { get; }

    /// <summary>
    /// The new status name.
    /// </summary>
    public string ToStatus { get; }

    /// <summary>
    /// The previous status code.
    /// </summary>
    public int FromStatusCode { get; }

    /// <summary>
    /// The new status code.
    /// </summary>
    public int ToStatusCode { get; }

    /// <summary>
    /// Whether the new status requires attention.
    /// </summary>
    public bool RequiresAttention { get; }

    /// <summary>
    /// Whether the machine is powered in the new status.
    /// </summary>
    public bool IsPowered { get; }

    /// <summary>
    /// Who triggered the status change.
    /// </summary>
    public string ChangedBy { get; }

    /// <summary>
    /// Additional context or reason for the change.
    /// </summary>
    public string? ChangeReason { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineStatusChangedEvent"/> class.
    /// </summary>
    public MachineStatusChangedEvent(
        Guid machineId,
        string serialNumber,
        string fromStatus,
        string toStatus,
        int fromStatusCode,
        int toStatusCode,
        bool requiresAttention,
        bool isPowered,
        string changedBy,
        string? changeReason = null)
        : base(machineId, "Machine")
    {
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        FromStatus = fromStatus ?? throw new ArgumentNullException(nameof(fromStatus));
        ToStatus = toStatus ?? throw new ArgumentNullException(nameof(toStatus));
        FromStatusCode = fromStatusCode;
        ToStatusCode = toStatusCode;
        RequiresAttention = requiresAttention;
        IsPowered = isPowered;
        ChangedBy = changedBy ?? throw new ArgumentNullException(nameof(changedBy));
        ChangeReason = changeReason;
        
        SetTriggeredBy(changedBy);
    }
}

