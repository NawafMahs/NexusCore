using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Recipes;

/// <summary>
/// Write-only repository interface for Recipe entities.
/// </summary>
public interface IRecipeWriteOnlyRepository : IWriteOnlyRepository<Recipe, Guid>
{
}
