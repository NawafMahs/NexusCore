using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Recipes;

/// <summary>
/// Implementation of the recipe write-only repository.
/// </summary>
internal class RecipeWriteOnlyRepository : BaseWriteOnlyRepository<Recipe, Guid>, IRecipeWriteOnlyRepository
{
    private readonly ApplicationDbContext _appDbContext;

    public RecipeWriteOnlyRepository(ApplicationDbContext appDbContext)
        : base(appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task UpdateNameAsync(Guid id, string name)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.Name, name)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task UpdateCodeAsync(Guid id, string code)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.Code, code.ToUpperInvariant())
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task UpdateDescriptionAsync(Guid id, string description)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.Description, description)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task UpdateTemperatureParametersAsync(Guid id, decimal heatingGoal, decimal coolingGoal, decimal pouringGoal)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.HeatingGoal, heatingGoal)
                .SetProperty(r => r.CoolingGoal, coolingGoal)
                .SetProperty(r => r.PouringGoal, pouringGoal)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task UpdateMixingParametersAsync(Guid id, decimal mixerSpeed, decimal vibrationIntensity)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.MixerSpeed, mixerSpeed)
                .SetProperty(r => r.VibrationIntensity, vibrationIntensity)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task UpdateToleranceAsync(Guid id, decimal temperatureTolerance)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.TemperatureTolerance, temperatureTolerance)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task UpdateEstimatedCycleTimeAsync(Guid id, int estimatedCycleTimeMinutes)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.EstimatedCycleTimeMinutes, estimatedCycleTimeMinutes)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task ActivateAsync(Guid id)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.IsActive, true)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task DeactivateAsync(Guid id)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.IsActive, false)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task ApproveAsync(Guid id, string approvedBy, DateTime approvedAt)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.IsApproved, true)
                .SetProperty(r => r.ApprovedBy, approvedBy)
                .SetProperty(r => r.ApprovedAt, approvedAt)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task RevokeApprovalAsync(Guid id)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.IsApproved, false)
                .SetProperty(r => r.ApprovedBy, (string?)null)
                .SetProperty(r => r.ApprovedAt, (DateTime?)null)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task UpdateVersionAsync(Guid id, int version)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.Version, version)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task UpdateTargetMachineAsync(Guid id, Guid targetMachineId)
    {
        await _appDbContext.Recipes
            .Where(r => r.Id.Equals(id))
            .ExecuteUpdateAsync(recipe => recipe
                .SetProperty(r => r.TargetMachineId, targetMachineId)
                .SetProperty(r => r.LastModifiedAt, DateTime.UtcNow));
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        await DeactivateAsync(id);
    }

    public async Task AddStepAsync(Guid recipeId, RecipeStep step)
    {
        _appDbContext.RecipeSteps.Add(step);
    }

    public async Task RemoveStepAsync(Guid recipeId, int stepNumber)
    {
        await _appDbContext.RecipeSteps
            .Where(s => s.RecipeRef == recipeId && s.StepNumber == stepNumber)
            .ExecuteDeleteAsync();
    }

    public async Task UpdateStepAsync(Guid recipeId, int stepNumber, string description, int durationMinutes, decimal? targetTemperature)
    {
        await _appDbContext.RecipeSteps
            .Where(s => s.RecipeRef == recipeId && s.StepNumber == stepNumber)
            .ExecuteUpdateAsync(step => step
                .SetProperty(s => s.Description, description)
                .SetProperty(s => s.DurationMinutes, durationMinutes)
                .SetProperty(s => s.TargetTemperature, targetTemperature));
    }
}
