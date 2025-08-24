using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Recipes;

/// <summary>
/// Repository interface for read-only recipe operations.
/// </summary>
public interface IRecipeReadOnlyRepository : IReadOnlyRepository<Recipe, Guid>
{
    /// <summary>
    /// Gets all active recipes.
    /// </summary>
    /// <returns>A list of active recipes.</returns>
    Task<List<Recipe>> GetAllActiveAsync();
    
    /// <summary>
    /// Gets a recipe by code.
    /// </summary>
    /// <param name="code">The recipe code to search for.</param>
    /// <returns>The recipe with the specified code, or null if not found.</returns>
    Task<Recipe?> GetByCodeAsync(string code);
    
    /// <summary>
    /// Gets recipes by machine ID.
    /// </summary>
    /// <param name="machineId">The machine ID to search for.</param>
    /// <returns>A list of recipes for the specified machine.</returns>
    Task<List<Recipe>> GetByMachineIdAsync(Guid machineId);
    
    /// <summary>
    /// Checks if a recipe with the specified code exists.
    /// </summary>
    /// <param name="code">The recipe code to check.</param>
    /// <returns>True if a recipe with the code exists, false otherwise.</returns>
    Task<bool> ExistsByCodeAsync(string code);
    
    /// <summary>
    /// Checks if a recipe with the specified name exists.
    /// </summary>
    /// <param name="name">The recipe name to check.</param>
    /// <returns>True if a recipe with the name exists, false otherwise.</returns>
    Task<bool> ExistsByNameAsync(string name);
    
    /// <summary>
    /// Gets recipes with their steps included.
    /// </summary>
    /// <param name="includeSteps">Whether to include recipe steps.</param>
    /// <returns>A list of recipes with optional steps.</returns>
    Task<List<Recipe>> GetAllWithStepsAsync(bool includeSteps = true);
    
    /// <summary>
    /// Gets a recipe by ID with steps included.
    /// </summary>
    /// <param name="id">The recipe ID.</param>
    /// <returns>The recipe with steps, or null if not found.</returns>
    Task<Recipe?> GetByIdWithStepsAsync(Guid id);
    
    /// <summary>
    /// Gets approved recipes only.
    /// </summary>
    /// <returns>A list of approved recipes.</returns>
    Task<List<Recipe>> GetApprovedRecipesAsync();
    
    /// <summary>
    /// Gets recipes by version.
    /// </summary>
    /// <param name="version">The recipe version.</param>
    /// <returns>A list of recipes with the specified version.</returns>
    Task<List<Recipe>> GetByVersionAsync(int version);
    
    /// <summary>
    /// Gets the latest version of a recipe by code.
    /// </summary>
    /// <param name="code">The recipe code.</param>
    /// <returns>The latest version of the recipe, or null if not found.</returns>
    Task<Recipe?> GetLatestVersionByCodeAsync(string code);
    
    /// <summary>
    /// Searches recipes by name or code.
    /// </summary>
    /// <param name="searchTerm">The search term.</param>
    /// <returns>A list of recipes matching the search term.</returns>
    Task<List<Recipe>> SearchAsync(string searchTerm);
    
    /// <summary>
    /// Gets recipes created by a specific user.
    /// </summary>
    /// <param name="createdBy">The user who created the recipes.</param>
    /// <returns>A list of recipes created by the specified user.</returns>
    Task<List<Recipe>> GetByCreatedByAsync(string createdBy);
    
    /// <summary>
    /// Gets recipes within a temperature range.
    /// </summary>
    /// <param name="minTemperature">Minimum temperature.</param>
    /// <param name="maxTemperature">Maximum temperature.</param>
    /// <returns>A list of recipes within the temperature range.</returns>
    Task<List<Recipe>> GetByTemperatureRangeAsync(decimal minTemperature, decimal maxTemperature);
    
    /// <summary>
    /// Gets recipes with estimated cycle time within a range.
    /// </summary>
    /// <param name="minMinutes">Minimum cycle time in minutes.</param>
    /// <param name="maxMinutes">Maximum cycle time in minutes.</param>
    /// <returns>A list of recipes within the cycle time range.</returns>
    Task<List<Recipe>> GetByCycleTimeRangeAsync(int minMinutes, int maxMinutes);
}
