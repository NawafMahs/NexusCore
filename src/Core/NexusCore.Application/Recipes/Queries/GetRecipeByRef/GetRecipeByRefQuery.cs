using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Application.Recipes.Responses;

namespace NexusCore.Application.Recipes.Queries.GetRecipeByRef;

/// <summary>
/// Query to get a recipe by its reference.
/// </summary>
/// <param name="RecipeRef">The recipe reference.</param>
public sealed record GetRecipeByRefQuery(Guid RecipeRef) : IRequest<Result<RecipeResponse>>;