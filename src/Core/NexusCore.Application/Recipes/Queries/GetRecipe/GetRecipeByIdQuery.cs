using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Queries.GetRecipe;

/// <summary>
/// Query to get a recipe by its ID.
/// </summary>
// TODO: Replace object with proper RecipeDto when defined in Application layer
public sealed class GetRecipeByIdQuery : IRequest<Result<object>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetRecipeByIdQuery"/>.
    /// </summary>
    /// <param name="id">The recipe ID.</param>
    public GetRecipeByIdQuery(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// Gets the recipe ID.
    /// </summary>
    public Guid Id { get; }
}

