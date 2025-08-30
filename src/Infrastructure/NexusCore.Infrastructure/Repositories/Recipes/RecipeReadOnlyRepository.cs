using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Recipes;

/// <summary>
/// Read-only repository implementation for Recipe entities.
/// </summary>
internal sealed class RecipeReadOnlyRepository : BaseReadOnlyRepository<Recipe, Guid>, IRecipeReadOnlyRepository
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeReadOnlyRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public RecipeReadOnlyRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByCodeAsync(Guid machineRef, string code, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .AnyAsync(r => r.MachineRef == machineRef && r.Code == code, cancellationToken);
    }


    /// <inheritdoc />
    public async Task<List<Recipe>> GetByMachineAsync(Guid machineRef, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(r => r.MachineRef == machineRef)
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);
    }
}
