using NexusCore.Domain.Common;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Machines.ValueObjects;

namespace NexusCore.Domain.Machines.Events;

/// <summary>
/// Event raised when a machine is brought online.
/// </summary>
public sealed class MachineBroughtOnlineEvent : DomainEvent
{
    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The previous status before coming online.
    /// </summary>
    public string PreviousStatus { get; }

    /// <summary>
    /// The operator who brought the machine online.
    /// </summary>
    public string Operator { get; }

    /// <summary>
    /// The machine type reference.
    /// </summary>
    public Guid MachineTypeRef { get; }

    /// <summary>
    /// The branch where the machine is located.
    /// </summary>
    public Guid BranchRef { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineBroughtOnlineEvent"/> class.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    /// <param name="serialNumber">The machine serial number.</param>
    /// <param name="previousStatus">The previous status.</param>
    /// <param name="operator">The operator who brought it online.</param>
    /// <param name="machineTypeRef">The machine type reference.</param>
    /// <param name="branchRef">The branch reference.</param>
    public MachineBroughtOnlineEvent(
        Guid machineId,
        string serialNumber,
        string previousStatus,
        string @operator,
        Guid machineTypeRef,
        Guid branchRef)
        : base(machineId, "Machine")
    {
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        PreviousStatus = previousStatus ?? throw new ArgumentNullException(nameof(previousStatus));
        Operator = @operator ?? throw new ArgumentNullException(nameof(@operator));
        MachineTypeRef = machineTypeRef;
        BranchRef = branchRef;
        
        SetTriggeredBy(@operator);
    }

    /// <summary>
    /// Creates an event from a machine entity.
    /// </summary>
    /// <param name="machine">The machine entity.</param>
    /// <param name="previousStatus">The previous status.</param>
    /// <param name="operator">The operator.</param>
    /// <returns>A new MachineBroughtOnlineEvent.</returns>
    //public static MachineBroughtOnlineEvent FromMachine(
    //    Machine machine, 
    //    MachineStatus previousStatus, 
    //    string @operator)
    //{
    //    return new MachineBroughtOnlineEvent(
    //        machine.Id,
    //        machine.SerialNumber,
    //        previousStatus.Name,
    //        @operator,
    //        machine.MachineTypeRef,
    //        machine.BranchRef);
    //}
}
