using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands.DeleteRecipe;

/// <summary>
/// Command to delete a recipe.
/// </summary>
public sealed class DeleteRecipeCommand : IRequest<Result>
{
    /// <summary>
    /// Initializes a new instance of <see cref="DeleteRecipeCommand"/>.
    /// </summary>
    /// <param name="id">The recipe ID to delete.</param>
    public DeleteRecipeCommand(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// Gets the recipe ID to delete.
    /// </summary>
    public Guid Id { get; }
}

