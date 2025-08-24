using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when recipe reading from a machine is completed successfully.
/// </summary>
public sealed class RecipeReadingFromMachineCompletedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the machine that was read from.
    /// </summary>
    public Guid MachineId { get; }

    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string MachineSerialNumber { get; }

    /// <summary>
    /// The total number of recipes found on the machine.
    /// </summary>
    public int TotalRecipesFound { get; }

    /// <summary>
    /// The number of active recipes found on the machine.
    /// </summary>
    public int ActiveRecipesFound { get; }

    /// <summary>
    /// The user who initiated the reading operation.
    /// </summary>
    public string InitiatedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeReadingFromMachineCompletedEvent"/> class.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    /// <param name="machineSerialNumber">The serial number of the machine.</param>
    /// <param name="totalRecipesFound">The total number of recipes found.</param>
    /// <param name="activeRecipesFound">The number of active recipes found.</param>
    /// <param name="initiatedBy">The user who initiated the operation.</param>
    public RecipeReadingFromMachineCompletedEvent(
        Guid machineId,
        string machineSerialNumber,
        int totalRecipesFound,
        int activeRecipesFound,
        string initiatedBy)
        : base(machineId, "Machine")
    {
        MachineId = machineId;
        MachineSerialNumber = machineSerialNumber ?? throw new ArgumentNullException(nameof(machineSerialNumber));
        TotalRecipesFound = totalRecipesFound;
        ActiveRecipesFound = activeRecipesFound;
        InitiatedBy = initiatedBy ?? throw new ArgumentNullException(nameof(initiatedBy));

        if (!string.IsNullOrEmpty(initiatedBy))
        {
            SetTriggeredBy(initiatedBy);
        }

        // Add metadata
        AddMetadata("MachineSerialNumber", machineSerialNumber);
        AddMetadata("TotalRecipesFound", totalRecipesFound);
        AddMetadata("ActiveRecipesFound", activeRecipesFound);
        AddMetadata("OperationType", "RecipeReadingCompleted");
    }
}
