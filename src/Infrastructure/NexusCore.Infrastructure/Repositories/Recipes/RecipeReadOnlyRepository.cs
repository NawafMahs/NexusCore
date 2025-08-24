using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Recipes;

/// <summary>
/// Implementation of the recipe read-only repository.
/// </summary>
internal class RecipeReadOnlyRepository : BaseReadOnlyRepository<Recipe, Guid>, IRecipeReadOnlyRepository
{
    private readonly ApplicationDbContext _dbContext;

    public RecipeReadOnlyRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        : base(contextFactory)
    {
        _dbContext = contextFactory.CreateDbContext();
    }

    /// <inheritdoc />
    public async Task<List<Recipe>> GetAllActiveAsync()
    {
        return await _dbContext.Recipes
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Recipe?> GetByCodeAsync(string code)
    {
        return await _dbContext.Recipes
            .FirstOrDefaultAsync(r => r.Code == code.ToUpperInvariant());
    }

    /// <inheritdoc />
    public async Task<List<Recipe>> GetByMachineIdAsync(Guid machineId)
    {
        return await _dbContext.Recipes
            .Where(r => r.TargetMachineId == machineId)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByCodeAsync(string code)
    {
        return await _dbContext.Recipes
            .AnyAsync(r => r.Code == code.ToUpperInvariant());
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _dbContext.Recipes
            .AnyAsync(r => r.Name == name);
    }

    /// <inheritdoc />
    public async Task<List<Recipe>> GetAllWithStepsAsync(bool includeSteps = true)
    {
        var query = _dbContext.Recipes.AsQueryable();

        if (includeSteps)
        {
            query = query.Include(r => r.Steps);
        }

        return await query
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Recipe?> GetByIdWithStepsAsync(Guid id)
    {
        return await _dbContext.Recipes
            .Include(r => r.Steps)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    /// <inheritdoc />
    public async Task<List<Recipe>> GetApprovedRecipesAsync()
    {
        return await _dbContext.Recipes
            .Where(r => r.IsActive && r.IsApproved)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<Recipe>> GetByVersionAsync(int version)
    {
        return await _dbContext.Recipes
            .Where(r => r.Version == version)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Recipe?> GetLatestVersionByCodeAsync(string code)
    {
        return await _dbContext.Recipes
            .Where(r => r.Code == code.ToUpperInvariant())
            .OrderByDescending(r => r.Version)
            .FirstOrDefaultAsync();
    }

    /// <inheritdoc />
    public async Task<List<Recipe>> SearchAsync(string searchTerm)
    {
        var lowerSearchTerm = searchTerm.ToLowerInvariant();
        
        return await _dbContext.Recipes
            .Where(r => r.IsActive && 
                       (r.Name.ToLower().Contains(lowerSearchTerm) || 
                        r.Code.ToLower().Contains(lowerSearchTerm) ||
                        r.Description.ToLower().Contains(lowerSearchTerm)))
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<Recipe>> GetByCreatedByAsync(string createdBy)
    {
        return await _dbContext.Recipes
            .Where(r => r.CreatedBy == createdBy)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<Recipe>> GetByTemperatureRangeAsync(decimal minTemperature, decimal maxTemperature)
    {
        return await _dbContext.Recipes
            .Where(r => r.IsActive && 
                       r.HeatingGoal >= minTemperature && 
                       r.HeatingGoal <= maxTemperature)
            .OrderBy(r => r.HeatingGoal)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<Recipe>> GetByCycleTimeRangeAsync(int minMinutes, int maxMinutes)
    {
        return await _dbContext.Recipes
            .Where(r => r.IsActive && 
                       r.EstimatedCycleTimeMinutes >= minMinutes && 
                       r.EstimatedCycleTimeMinutes <= maxMinutes)
            .OrderBy(r => r.EstimatedCycleTimeMinutes)
            .ToListAsync();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _dbContext?.Dispose();
        }
        base.Dispose(disposing);
    }
}
