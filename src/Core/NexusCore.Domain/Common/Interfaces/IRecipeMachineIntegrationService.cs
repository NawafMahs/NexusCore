using NexusCore.Domain.Recipes.Entities;

namespace NexusCore.Domain.Common.Interfaces;

/// <summary>
/// Interface for Recipe-Machine integration service.
/// Handles the complete Recipe-Machine integration workflow via RabbitMQ.
/// </summary>
public interface IRecipeMachineIntegrationService
{
    /// <summary>
    /// Executes the complete Recipe-Machine integration workflow.
    /// 1. Verifies target Machine exists in database
    /// 2. Sends command via RabbitMQ to connect to Machine
    /// 3. Retrieves existing recipes from Machine
    /// 4. Adds new Recipe to Machine's database
    /// 5. Waits for success response
    /// 6. Saves Recipe to NexusCore database
    /// </summary>
    /// <param name="recipe">The recipe to integrate with the machine.</param>
    /// <param name="initiatedBy">Who is initiating the integration.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Integration result with success status and details.</returns>
    Task<RecipeMachineIntegrationResult> IntegrateRecipeWithMachineAsync(
        Recipe recipe, 
        string initiatedBy, 
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Result of Recipe-Machine integration operation.
/// </summary>
public class RecipeMachineIntegrationResult
{
    public Guid RecipeId { get; set; }
    public Guid MachineId { get; set; }
    public string MachineSerialNumber { get; set; } = string.Empty;
    public string InitiatedBy { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public bool ConnectionEstablished { get; set; }
    public int ExistingRecipesCount { get; set; }
}
