using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when recipe deployment to a machine fails.
/// </summary>
public sealed class RecipeDeploymentToMachineFailedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the recipe that failed to deploy.
    /// </summary>
    public Guid RecipeId { get; }

    /// <summary>
    /// The code of the recipe that failed to deploy.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The ID of the target machine.
    /// </summary>
    public Guid MachineId { get; }

    /// <summary>
    /// The serial number of the target machine.
    /// </summary>
    public string MachineSerialNumber { get; }

    /// <summary>
    /// The error message describing why the deployment failed.
    /// </summary>
    public string ErrorMessage { get; }

    /// <summary>
    /// The user who initiated the deployment.
    /// </summary>
    public string InitiatedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeDeploymentToMachineFailedEvent"/> class.
    /// </summary>
    /// <param name="recipeId">The ID of the recipe.</param>
    /// <param name="recipeCode">The code of the recipe.</param>
    /// <param name="machineId">The ID of the target machine.</param>
    /// <param name="machineSerialNumber">The serial number of the target machine.</param>
    /// <param name="errorMessage">The error message.</param>
    /// <param name="initiatedBy">The user who initiated the deployment.</param>
    public RecipeDeploymentToMachineFailedEvent(
        Guid recipeId,
        string recipeCode,
        Guid machineId,
        string machineSerialNumber,
        string errorMessage,
        string initiatedBy)
        : base(recipeId, "Recipe")
    {
        RecipeId = recipeId;
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        MachineId = machineId;
        MachineSerialNumber = machineSerialNumber ?? throw new ArgumentNullException(nameof(machineSerialNumber));
        ErrorMessage = errorMessage ?? throw new ArgumentNullException(nameof(errorMessage));
        InitiatedBy = initiatedBy ?? throw new ArgumentNullException(nameof(initiatedBy));

        if (!string.IsNullOrEmpty(initiatedBy))
        {
            SetTriggeredBy(initiatedBy);
        }

        // Add metadata
        AddMetadata("RecipeCode", recipeCode);
        AddMetadata("MachineId", machineId);
        AddMetadata("MachineSerialNumber", machineSerialNumber);
        AddMetadata("ErrorMessage", errorMessage);
        AddMetadata("OperationType", "RecipeDeploymentFailed");
    }
}
