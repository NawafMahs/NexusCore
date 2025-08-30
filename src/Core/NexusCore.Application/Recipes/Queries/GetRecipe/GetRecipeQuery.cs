using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;

namespace NexusCore.Application.Recipes.Queries.GetRecipe;

/// <summary>
/// Query to get a recipe by its ID.
/// </summary>
/// <param name="Id">The ID of the recipe to retrieve.</param>
public sealed record GetRecipeQuery(Guid Id) : IRequest<Result<Recipe>>;
