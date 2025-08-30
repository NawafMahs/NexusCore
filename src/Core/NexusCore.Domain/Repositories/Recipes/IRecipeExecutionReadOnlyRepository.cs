using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Recipes;

/// <summary>
/// Read-only repository interface for RecipeExecution entities.
/// </summary>
public interface IRecipeExecutionReadOnlyRepository : IReadOnlyRepository<RecipeExecution, Guid>
{
    /// <summary>
    /// Gets recipe executions for a specific machine.
    /// </summary>
    /// <param name="machineRef">The machine reference.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of recipe executions for the machine.</returns>
    Task<List<RecipeExecution>> GetByMachineAsync(Guid machineRef, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets recipe executions for a specific recipe.
    /// </summary>
    /// <param name="recipeRef">The recipe reference.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of recipe executions for the recipe.</returns>
    Task<List<RecipeExecution>> GetByRecipeAsync(Guid recipeRef, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all recipe executions with optional filtering.
    /// </summary>
    /// <param name="machineRef">Optional machine reference filter.</param>
    /// <param name="recipeRef">Optional recipe reference filter.</param>
    /// <param name="activeOnly">Filter for active executions only.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of recipe executions matching the criteria.</returns>
    Task<List<RecipeExecution>> GetAllAsync(
        Guid? machineRef = null,
        Guid? recipeRef = null,
        bool activeOnly = false,
        CancellationToken cancellationToken = default);
}