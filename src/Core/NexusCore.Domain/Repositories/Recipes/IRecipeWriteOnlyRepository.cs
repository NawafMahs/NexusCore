using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Recipes;

/// <summary>
/// Repository interface for write-only recipe operations.
/// </summary>
public interface IRecipeWriteOnlyRepository : IWriteOnlyRepository<Recipe, Guid>
{
    /// <summary>
    /// Updates the recipe name.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="name">New recipe name.</param>
    Task UpdateNameAsync(Guid id, string name);
    
    /// <summary>
    /// Updates the recipe code.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="code">New recipe code.</param>
    Task UpdateCodeAsync(Guid id, string code);
    
    /// <summary>
    /// Updates the recipe description.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="description">New recipe description.</param>
    Task UpdateDescriptionAsync(Guid id, string description);
    
    /// <summary>
    /// Updates the recipe temperature parameters.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="heatingGoal">Heating temperature goal.</param>
    /// <param name="coolingGoal">Cooling temperature goal.</param>
    /// <param name="pouringGoal">Pouring temperature goal.</param>
    Task UpdateTemperatureParametersAsync(Guid id, decimal heatingGoal, decimal coolingGoal, decimal pouringGoal);
    
    /// <summary>
    /// Updates the recipe mixing parameters.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="mixerSpeed">Mixer speed percentage.</param>
    /// <param name="vibrationIntensity">Vibration intensity percentage.</param>
    Task UpdateMixingParametersAsync(Guid id, decimal mixerSpeed, decimal vibrationIntensity);
    
    /// <summary>
    /// Updates the recipe tolerance settings.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="temperatureTolerance">Temperature tolerance.</param>
    Task UpdateToleranceAsync(Guid id, decimal temperatureTolerance);
    
    /// <summary>
    /// Updates the recipe estimated cycle time.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="estimatedCycleTimeMinutes">Estimated cycle time in minutes.</param>
    Task UpdateEstimatedCycleTimeAsync(Guid id, int estimatedCycleTimeMinutes);
    
    /// <summary>
    /// Activates a recipe.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    Task ActivateAsync(Guid id);
    
    /// <summary>
    /// Deactivates a recipe.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    Task DeactivateAsync(Guid id);
    
    /// <summary>
    /// Approves a recipe.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="approvedBy">Who approved the recipe.</param>
    /// <param name="approvedAt">When the recipe was approved.</param>
    Task ApproveAsync(Guid id, string approvedBy, DateTime approvedAt);
    
    /// <summary>
    /// Revokes approval of a recipe.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    Task RevokeApprovalAsync(Guid id);
    
    /// <summary>
    /// Updates the recipe version.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="version">New version number.</param>
    Task UpdateVersionAsync(Guid id, int version);
    
    /// <summary>
    /// Updates the target machine for the recipe.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    /// <param name="targetMachineId">New target machine ID.</param>
    Task UpdateTargetMachineAsync(Guid id, Guid targetMachineId);
    
    /// <summary>
    /// Soft deletes a recipe by setting IsActive to false.
    /// </summary>
    /// <param name="id">Recipe ID.</param>
    Task SoftDeleteAsync(Guid id);
    
    /// <summary>
    /// Adds a step to a recipe.
    /// </summary>
    /// <param name="recipeId">Recipe ID.</param>
    /// <param name="step">The recipe step to add.</param>
    Task AddStepAsync(Guid recipeId, RecipeStep step);
    
    /// <summary>
    /// Removes a step from a recipe.
    /// </summary>
    /// <param name="recipeId">Recipe ID.</param>
    /// <param name="stepNumber">Step number to remove.</param>
    Task RemoveStepAsync(Guid recipeId, int stepNumber);
    
    /// <summary>
    /// Updates a recipe step.
    /// </summary>
    /// <param name="recipeId">Recipe ID.</param>
    /// <param name="stepNumber">Step number to update.</param>
    /// <param name="description">New step description.</param>
    /// <param name="durationMinutes">New step duration.</param>
    /// <param name="targetTemperature">New target temperature.</param>
    Task UpdateStepAsync(Guid recipeId, int stepNumber, string description, int durationMinutes, decimal? targetTemperature);
}
