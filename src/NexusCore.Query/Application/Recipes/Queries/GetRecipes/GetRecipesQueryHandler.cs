using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Query.Extensions;
using NexusCore.Query.QueriesModel.Recipe;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.Recipes.Queries.GetRecipes;

/// <summary>
/// Handler for the <see cref="GetRecipesQuery"/> to retrieve recipes with pagination and filtering.
/// </summary>
internal class GetRecipesQueryHandler : IRequestHandler<GetRecipesQuery, Result<PaginatedList<RecipeQueryModel>>>
{
    private readonly IRecipeReadOnlyRepository _repository;

    public GetRecipesQueryHandler(IRecipeReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<PaginatedList<RecipeQueryModel>>> Handle(GetRecipesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get the base query with projection
            var query = _repository.GetAll(r => new RecipeQueryModel(
                r.Id,
                r.Name,
                r.Code,
                r.Description,
                r.HeatingTemperature,
                r.CoolingTemperature,
                r.PouringTemperature,
                r.MachineRef,
                null, // CompanyRef removed
                r.Version,
                r.IsActive,
                r.IsApproved,
                r.EstimatedCycleTimeMinutes,
                r.CreatedAt,
                r.LastModifiedAt,
                r.ApprovedBy,
                r.ApprovedAt
            ));

            // Apply filtering based on query parameters
            if (request.MachineRef.HasValue)
            {
                query = query.Where(r => r.MachineRef == request.MachineRef.Value);
            }

            if (request.ActiveOnly)
            {
                query = query.Where(r => r.IsActive);
            }

            if (request.ApprovedOnly)
            {
                query = query.Where(r => r.IsApproved);
            }

            // Apply pagination
            var pagedResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return Result<PaginatedList<RecipeQueryModel>>.Success(pagedResult, Resources.SuccessMessages.RetrievedMultiple);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<RecipeQueryModel>>.Error($"Error retrieving recipes: {ex.Message}");
        }
    }
}