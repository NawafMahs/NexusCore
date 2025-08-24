using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when recipe deployment to a machine is completed successfully.
/// </summary>
public sealed class RecipeDeploymentToMachineCompletedEvent : DomainEvent
{
    /// <summary>
    /// The ID of the recipe that was deployed.
    /// </summary>
    public Guid RecipeId { get; }

    /// <summary>
    /// The code of the recipe that was deployed.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The name of the recipe that was deployed.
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
    /// Whether the recipe was activated on the machine after deployment.
    /// </summary>
    public bool RecipeActivated { get; }

    /// <summary>
    /// The deployment time in milliseconds.
    /// </summary>
    public long DeploymentTimeMs { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeDeploymentToMachineCompletedEvent"/> class.
    /// </summary>
    /// <param name="recipeId">The ID of the recipe.</param>
    /// <param name="recipeCode">The code of the recipe.</param>
    /// <param name="recipeName">The name of the recipe.</param>
    /// <param name="machineId">The ID of the target machine.</param>
    /// <param name="machineSerialNumber">The serial number of the target machine.</param>
    /// <param name="initiatedBy">The user who initiated the deployment.</param>
    /// <param name="recipeActivated">Whether the recipe was activated.</param>
    /// <param name="deploymentTimeMs">The deployment time in milliseconds.</param>
    public RecipeDeploymentToMachineCompletedEvent(
        Guid recipeId,
        string recipeCode,
        string recipeName,
        Guid machineId,
        string machineSerialNumber,
        string initiatedBy,
        bool recipeActivated,
        long deploymentTimeMs)
        : base(recipeId, "Recipe")
    {
        RecipeId = recipeId;
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RecipeName = recipeName ?? throw new ArgumentNullException(nameof(recipeName));
        MachineId = machineId;
        MachineSerialNumber = machineSerialNumber ?? throw new ArgumentNullException(nameof(machineSerialNumber));
        InitiatedBy = initiatedBy ?? throw new ArgumentNullException(nameof(initiatedBy));
        RecipeActivated = recipeActivated;
        DeploymentTimeMs = deploymentTimeMs;

        if (!string.IsNullOrEmpty(initiatedBy))
        {
            SetTriggeredBy(initiatedBy);
        }

        // Add metadata
        AddMetadata("RecipeCode", recipeCode);
        AddMetadata("RecipeName", recipeName);
        AddMetadata("MachineId", machineId);
        AddMetadata("MachineSerialNumber", machineSerialNumber);
        AddMetadata("RecipeActivated", recipeActivated);
        AddMetadata("DeploymentTimeMs", deploymentTimeMs);
        AddMetadata("OperationType", "RecipeDeploymentCompleted");
    }
}
