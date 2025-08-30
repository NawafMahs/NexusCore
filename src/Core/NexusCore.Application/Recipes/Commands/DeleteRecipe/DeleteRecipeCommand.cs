using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands.DeleteRecipe;

/// <summary>
/// Command to delete a recipe.
/// </summary>
/// <param name="RecipeRef">The recipe reference to delete.</param>
public sealed record DeleteRecipeCommand(Guid RecipeRef) : IRequest<Result>;
