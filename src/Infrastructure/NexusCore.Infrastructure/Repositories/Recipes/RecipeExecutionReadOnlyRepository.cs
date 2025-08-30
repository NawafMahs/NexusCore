using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Recipes;

/// <summary>
/// Read-only repository implementation for RecipeExecution entities.
/// </summary>
internal sealed class RecipeExecutionReadOnlyRepository : BaseReadOnlyRepository<RecipeExecution, Guid>, IRecipeExecutionReadOnlyRepository
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeExecutionReadOnlyRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public RecipeExecutionReadOnlyRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<List<RecipeExecution>> GetByMachineAsync(Guid machineRef, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(re => re.Machine)
            .Include(re => re.Recipe)
            .Where(re => re.MachineRef == machineRef)
            .OrderByDescending(re => re.StartTime)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<RecipeExecution>> GetByRecipeAsync(Guid recipeRef, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(re => re.Machine)
            .Include(re => re.Recipe)
            .Where(re => re.RecipeRef == recipeRef)
            .OrderByDescending(re => re.StartTime)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<RecipeExecution>> GetAllAsync(
        Guid? machineRef = null,
        Guid? recipeRef = null,
        bool activeOnly = false,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(re => re.Machine)
            .Include(re => re.Recipe)
            .AsQueryable();

        if (machineRef.HasValue)
        {
            query = query.Where(re => re.MachineRef == machineRef.Value);
        }

        if (recipeRef.HasValue)
        {
            query = query.Where(re => re.RecipeRef == recipeRef.Value);
        }

        if (activeOnly)
        {
            var now = DateTime.UtcNow;
            query = query.Where(re => re.StartTime <= now && re.EndTime >= now);
        }

        return await query
            .OrderByDescending(re => re.StartTime)
            .ToListAsync(cancellationToken);
    }
}