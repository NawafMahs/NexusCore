using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.Recipe;

namespace NexusCore.Query.Application.Recipes.Queries.GetRecipes;

/// <summary>
/// Query to retrieve recipes with optional filtering by machine and active status.
/// </summary>
/// <param name="MachineRef">Optional machine reference to filter by.</param>
/// <param name="ActiveOnly">Whether to return only active recipes.</param>
/// <param name="ApprovedOnly">Whether to return only approved recipes.</param>
/// <param name="PageNumber">Page number for pagination (starts at 1).</param>
/// <param name="PageSize">Number of items per page.</param>
public record GetRecipesQuery(
    Guid? MachineRef = null,
    bool ActiveOnly = false,
    bool ApprovedOnly = false,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<PaginatedList<RecipeQueryModel>>>;
