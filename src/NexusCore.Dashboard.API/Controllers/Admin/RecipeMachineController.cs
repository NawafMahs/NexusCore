using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.Recipes.Commands;
using NexusCore.Application.Recipes.Queries;
using NexusCore.Dashboard.API.Extensions;
using NexusCore.Dashboard.API.Models;

namespace NexusCore.Dashboard.API.Controllers.Admin;

/// <summary>
/// Controller for Recipe-Machine integration operations via RabbitMQ messaging.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RecipeMachineController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<RecipeMachineController> _logger;

    public RecipeMachineController(IMediator mediator, ILogger<RecipeMachineController> logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Reads/retrieves recipes from a specific machine via RabbitMQ messaging.
    /// </summary>
    /// <param name="machineId">The ID of the machine to read recipes from.</param>
    /// <param name="command">The recipe reading command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The recipes found on the machine.</returns>
    [HttpPost("ReadRecipes/{machineId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ReadRecipesFromMachineResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReadRecipesFromMachine(
        Guid machineId,
        [FromBody] ReadRecipesFromMachineCommand command,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Reading recipes from machine {MachineId} initiated by {InitiatedBy}",
            machineId, command.InitiatedBy);

        // Set the machine ID from the route parameter
        command.MachineId = machineId;

        var result = await _mediator.Send(command, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Deploys/sends a recipe to a specific machine via RabbitMQ messaging.
    /// </summary>
    /// <param name="recipeId">The ID of the recipe to deploy.</param>
    /// <param name="machineId">The ID of the target machine.</param>
    /// <param name="command">The recipe deployment command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deployment result.</returns>
    [HttpPost("DeployRecipe/{recipeId:guid}/ToMachine/{machineId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<DeployRecipeToMachineResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeployRecipeToMachine(
        Guid recipeId,
        Guid machineId,
        [FromBody] DeployRecipeToMachineCommand command,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deploying recipe {RecipeId} to machine {MachineId} initiated by {InitiatedBy}",
            recipeId, machineId, command.InitiatedBy);

        // Set the IDs from the route parameters
        command.RecipeId = recipeId;
        command.MachineId = machineId;

        var result = await _mediator.Send(command, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Gets the status of a recipe deployment operation.
    /// </summary>
    /// <param name="correlationId">The correlation ID of the deployment operation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deployment status.</returns>
    [HttpGet("DeploymentStatus/{correlationId}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDeploymentStatus(
        string correlationId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting deployment status for correlation ID {CorrelationId}", correlationId);

        // This would typically query a deployment status store or cache
        // For now, return a placeholder response
        var response = new
        {
            CorrelationId = correlationId,
            Status = "Completed", // This would come from actual status tracking
            LastUpdated = DateTime.UtcNow
        };

        return Ok(ApiResponse<object>.Ok(response));
    }

    /// <summary>
    /// Synchronizes recipes between NexusCore and a specific machine.
    /// </summary>
    /// <param name="machineId">The ID of the machine to synchronize with.</param>
    /// <param name="query">The synchronization query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The synchronization result.</returns>
    [HttpPost("SynchronizeRecipes/{machineId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<SynchronizeRecipesWithMachineResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SynchronizeRecipes(
        Guid machineId,
        [FromBody] SynchronizeRecipesWithMachineQuery query,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Synchronizing recipes for machine {MachineId} initiated by {InitiatedBy}",
            machineId, query.InitiatedBy);

        // Set the machine ID from the route parameter
        query.MachineId = machineId;

        var result = await _mediator.Send(query, cancellationToken);

        return result.ToActionResult();
    }
}
