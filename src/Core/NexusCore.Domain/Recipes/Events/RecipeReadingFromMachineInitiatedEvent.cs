using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when recipe reading from a machine is initiated.
/// </summary>
public sealed class RecipeReadingFromMachineInitiatedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the machine being read from.
    /// </summary>
    public Guid MachineId { get; }

    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string MachineSerialNumber { get; }

    /// <summary>
    /// The user who initiated the reading operation.
    /// </summary>
    public string InitiatedBy { get; }

    /// <summary>
    /// Whether inactive recipes are included in the reading.
    /// </summary>
    public bool IncludeInactive { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeReadingFromMachineInitiatedEvent"/> class.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    /// <param name="machineSerialNumber">The serial number of the machine.</param>
    /// <param name="initiatedBy">The user who initiated the operation.</param>
    /// <param name="includeInactive">Whether inactive recipes are included.</param>
    public RecipeReadingFromMachineInitiatedEvent(
        Guid machineId,
        string machineSerialNumber,
        string initiatedBy,
        bool includeInactive)
        : base(machineId, "Machine")
    {
        MachineId = machineId;
        MachineSerialNumber = machineSerialNumber ?? throw new ArgumentNullException(nameof(machineSerialNumber));
        InitiatedBy = initiatedBy ?? throw new ArgumentNullException(nameof(initiatedBy));
        IncludeInactive = includeInactive;

        if (!string.IsNullOrEmpty(initiatedBy))
        {
            SetTriggeredBy(initiatedBy);
        }

        // Add metadata
        AddMetadata("MachineSerialNumber", machineSerialNumber);
        AddMetadata("IncludeInactive", includeInactive);
        AddMetadata("OperationType", "RecipeReading");
    }
}
