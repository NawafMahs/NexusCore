using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands;

/// <summary>
/// Command to deploy/send a recipe to a specific machine via RabbitMQ messaging.
/// </summary>
public sealed class DeployRecipeToMachineCommand : IRequest<Result<DeployRecipeToMachineResponse>>
{
    /// <summary>
    /// The ID of the recipe to deploy.
    /// </summary>
    public Guid RecipeId { get; set; }

    /// <summary>
    /// The ID of the target machine.
    /// </summary>
    public Guid MachineId { get; set; }

    /// <summary>
    /// The user initiating the recipe deployment.
    /// </summary>
    public string InitiatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Optional deployment notes.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Whether to force deployment even if the recipe already exists on the machine.
    /// </summary>
    public bool ForceDeployment { get; set; } = false;

    /// <summary>
    /// Whether to activate the recipe on the machine after deployment.
    /// </summary>
    public bool ActivateAfterDeployment { get; set; } = true;

    /// <summary>
    /// Optional timeout in seconds for the operation (default: 60 seconds).
    /// </summary>
    public int TimeoutSeconds { get; set; } = 60;
}

/// <summary>
/// Response for deploying a recipe to a machine.
/// </summary>
public sealed class DeployRecipeToMachineResponse
{
    /// <summary>
    /// The ID of the recipe that was deployed.
    /// </summary>
    public Guid RecipeId { get; set; }

    /// <summary>
    /// The ID of the target machine.
    /// </summary>
    public Guid MachineId { get; set; }

    /// <summary>
    /// The serial number of the target machine.
    /// </summary>
    public string MachineSerialNumber { get; set; } = string.Empty;

    /// <summary>
    /// The recipe code that was deployed.
    /// </summary>
    public string RecipeCode { get; set; } = string.Empty;

    /// <summary>
    /// The recipe name that was deployed.
    /// </summary>
    public string RecipeName { get; set; } = string.Empty;

    /// <summary>
    /// When the deployment was initiated.
    /// </summary>
    public DateTime InitiatedAt { get; set; }

    /// <summary>
    /// When the deployment was completed.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// The user who initiated the deployment.
    /// </summary>
    public string InitiatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Whether the deployment was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Error message if the deployment failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Deployment notes.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Whether the recipe was activated on the machine after deployment.
    /// </summary>
    public bool RecipeActivated { get; set; }

    /// <summary>
    /// Whether this was a forced deployment (overwriting existing recipe).
    /// </summary>
    public bool WasForceDeployment { get; set; }

    /// <summary>
    /// The machine's response to the deployment.
    /// </summary>
    public string? MachineResponse { get; set; }

    /// <summary>
    /// The deployment correlation ID for tracking.
    /// </summary>
    public string CorrelationId { get; set; } = string.Empty;

    /// <summary>
    /// The total deployment time in milliseconds.
    /// </summary>
    public long DeploymentTimeMs => CompletedAt.HasValue 
        ? (long)(CompletedAt.Value - InitiatedAt).TotalMilliseconds 
        : 0;
}
