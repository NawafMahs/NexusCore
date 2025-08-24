using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when recipe deployment to a machine is initiated.
/// </summary>
public sealed class RecipeDeploymentToMachineInitiatedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the recipe being deployed.
    /// </summary>
    public Guid RecipeId { get; }

    /// <summary>
    /// The code of the recipe being deployed.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The name of the recipe being deployed.
    /// </summary>
    public string RecipeName { get; }

    /// <summary>
    /// The ID of the target machine.
    /// </summary>
    public Guid MachineId { get; }

    /// <summary>
    /// The serial number of the target machine.
    /// </summary>
    public string MachineSerialNumber { get; }

    /// <summary>
    /// The user who initiated the deployment.
    /// </summary>
    public string InitiatedBy { get; }

    /// <summary>
    /// Whether this is a forced deployment.
    /// </summary>
    public bool IsForceDeployment { get; }

    /// <summary>
    /// Whether the recipe should be activated after deployment.
    /// </summary>
    public bool ActivateAfterDeployment { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeDeploymentToMachineInitiatedEvent"/> class.
    /// </summary>
    /// <param name="recipeId">The ID of the recipe.</param>
    /// <param name="recipeCode">The code of the recipe.</param>
    /// <param name="recipeName">The name of the recipe.</param>
    /// <param name="machineId">The ID of the target machine.</param>
    /// <param name="machineSerialNumber">The serial number of the target machine.</param>
    /// <param name="initiatedBy">The user who initiated the deployment.</param>
    /// <param name="isForceDeployment">Whether this is a forced deployment.</param>
    /// <param name="activateAfterDeployment">Whether to activate after deployment.</param>
    public RecipeDeploymentToMachineInitiatedEvent(
        Guid recipeId,
        string recipeCode,
        string recipeName,
        Guid machineId,
        string machineSerialNumber,
        string initiatedBy,
        bool isForceDeployment,
        bool activateAfterDeployment)
        : base(recipeId, "Recipe")
    {
        RecipeId = recipeId;
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RecipeName = recipeName ?? throw new ArgumentNullException(nameof(recipeName));
        MachineId = machineId;
        MachineSerialNumber = machineSerialNumber ?? throw new ArgumentNullException(nameof(machineSerialNumber));
        InitiatedBy = initiatedBy ?? throw new ArgumentNullException(nameof(initiatedBy));
        IsForceDeployment = isForceDeployment;
        ActivateAfterDeployment = activateAfterDeployment;

        if (!string.IsNullOrEmpty(initiatedBy))
        {
            SetTriggeredBy(initiatedBy);
        }

        // Add metadata
        AddMetadata("RecipeCode", recipeCode);
        AddMetadata("RecipeName", recipeName);
        AddMetadata("MachineId", machineId);
        AddMetadata("MachineSerialNumber", machineSerialNumber);
        AddMetadata("IsForceDeployment", isForceDeployment);
        AddMetadata("ActivateAfterDeployment", activateAfterDeployment);
        AddMetadata("OperationType", "RecipeDeployment");
    }
}
