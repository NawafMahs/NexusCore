using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Events;

/// <summary>
/// Event raised when a machine is taken offline.
/// </summary>
public sealed class MachineTakenOfflineEvent : DomainEvent
{
    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The previous status before going offline.
    /// </summary>
    public string PreviousStatus { get; }

    /// <summary>
    /// The reason for taking the machine offline.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// The operator who took the machine offline.
    /// </summary>
    public string Operator { get; }

    /// <summary>
    /// Whether production was stopped as part of this action.
    /// </summary>
    public bool ProductionWasStopped { get; }

    /// <summary>
    /// The total operating hours at the time of going offline.
    /// </summary>
    public decimal TotalOperatingHours { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineTakenOfflineEvent"/> class.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    /// <param name="serialNumber">The machine serial number.</param>
    /// <param name="previousStatus">The previous status.</param>
    /// <param name="reason">The reason for going offline.</param>
    /// <param name="operator">The operator who took it offline.</param>
    /// <param name="productionWasStopped">Whether production was stopped.</param>
    /// <param name="totalOperatingHours">Total operating hours.</param>
    public MachineTakenOfflineEvent(
        Guid machineId,
        string serialNumber,
        string previousStatus,
        string? reason,
        string @operator,
        bool productionWasStopped,
        decimal totalOperatingHours)
        : base(machineId, "Machine")
    {
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        PreviousStatus = previousStatus ?? throw new ArgumentNullException(nameof(previousStatus));
        Reason = reason;
        Operator = @operator ?? throw new ArgumentNullException(nameof(@operator));
        ProductionWasStopped = productionWasStopped;
        TotalOperatingHours = totalOperatingHours;
        
        SetTriggeredBy(@operator);
    }
}

