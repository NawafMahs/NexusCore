using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Application.Recipes.Responses;

namespace NexusCore.Application.Recipes.Queries.GetAllRecipes;

/// <summary>
/// Query to get all recipes for a specific machine.
/// </summary>
/// <param name="MachineRef">The machine reference.</param>
/// <param name="ActiveOnly">Whether to return only active recipes.</param>
/// <param name="ApprovedOnly">Whether to return only approved recipes.</param>
public sealed record GetAllRecipesQuery(
    Guid MachineRef,
    bool ActiveOnly = false,
    bool ApprovedOnly = false
) : IRequest<Result<List<RecipeResponse>>>;