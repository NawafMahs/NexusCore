using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;

namespace NexusCore.Query.Application.Recipes.Queries.GetRecipe;

/// <summary>
/// Query to retrieve a specific recipe by its ID.
/// </summary>
public class GetRecipeQuery : IRequest<Result<Recipe>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetRecipeQuery"/>.
    /// </summary>
    /// <param name="id">The recipe ID to retrieve.</param>
    public GetRecipeQuery(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// The recipe ID to retrieve.
    /// </summary>
    public Guid Id { get; init; }
}
