using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Repositories.Base;

namespace NexusCore.Infrastructure.Repositories.Recipes;

/// <summary>
/// Write-only repository implementation for Recipe entities.
/// </summary>
internal sealed class RecipeWriteOnlyRepository : BaseWriteOnlyRepository<Recipe, Guid>, IRecipeWriteOnlyRepository
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeWriteOnlyRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public RecipeWriteOnlyRepository(ApplicationDbContext context) : base(context)
    {
    }
}
