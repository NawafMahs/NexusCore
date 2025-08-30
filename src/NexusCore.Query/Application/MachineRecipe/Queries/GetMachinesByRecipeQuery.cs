using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineRecipe;

namespace NexusCore.Query.Application.MachineRecipe.Queries;

/// <summary>
/// Query to get machines by recipe ID.
/// </summary>
public sealed class GetMachinesByRecipeQuery : IRequest<Result<IEnumerable<MachineRecipeQueryModel>>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetMachinesByRecipeQuery"/>.
    /// </summary>
    /// <param name="recipeId">The recipe ID.</param>
    public GetMachinesByRecipeQuery(Guid recipeId)
    {
        RecipeId = recipeId;
    }

    /// <summary>
    /// Gets the recipe ID.
    /// </summary>
    public Guid RecipeId { get; }
}
