using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Query.Application.MachineRecipe.Queries;
using NexusCore.Query.Extensions;
using NexusCore.Query.QueriesModel.MachineRecipe;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.MachineRecipe.Handlers;

/// <summary>
/// Handler for processing GetMachineRecipesQuery requests.
/// </summary>
internal class GetMachineRecipesQueryHandler : IRequestHandler<GetMachineRecipesQuery, Result<PaginatedList<MachineRecipeQueryModel>>>
{
    private readonly IRecipeExecutionReadOnlyRepository _repository;

    public GetMachineRecipesQueryHandler(IRecipeExecutionReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<PaginatedList<MachineRecipeQueryModel>>> Handle(GetMachineRecipesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get the base query with projection to MachineRecipeQueryModel
            var query = _repository.GetAll(re => new MachineRecipeQueryModel
            {
                Id = re.Id,
                MachineRef = re.MachineRef,
                RecipeRef = re.RecipeRef,
                MachineSerialNumber = re.Machine.SerialNumber,
                MachineName = re.Machine.Name,
                RecipeName = re.Recipe.Name,
                RecipeCode = re.Recipe.Code,
                StartTime = re.StartTime,
                EndTime = re.EndTime,
                IsActive = re.StartTime <= DateTime.UtcNow && re.EndTime >= DateTime.UtcNow,
                CreatedAt = re.StartTime, // Use StartTime as creation timestamp
                LastModifiedAt = re.EndTime == re.StartTime.AddMinutes(0) ? (DateTime?)null : re.EndTime // Use EndTime as last modified if different
            });

            // Filter by specific machine serial numbers if provided
            if (request.MachineSerialNumbers != null && request.MachineSerialNumbers.Any())
            {
                query = query.Where(mr => request.MachineSerialNumbers.Contains(mr.MachineSerialNumber));
            }

            // Apply filtering based on active status if requested
            if (request.ActiveOnly)
            {
                var now = DateTime.UtcNow;
                query = query.Where(mr => mr.StartTime <= now && mr.EndTime >= now);
            }

            // Apply search term filtering if provided
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchTerm = request.SearchTerm.ToLower();
                query = query.Where(mr => 
                    mr.MachineName.ToLower().Contains(searchTerm) ||
                    mr.MachineSerialNumber.ToLower().Contains(searchTerm) ||
                    mr.RecipeName.ToLower().Contains(searchTerm) ||
                    mr.RecipeCode.ToLower().Contains(searchTerm));
            }

            // Apply pagination
            var pagedResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return Result<PaginatedList<MachineRecipeQueryModel>>.Success(pagedResult, Resources.SuccessMessages.RetrievedMultiple);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<MachineRecipeQueryModel>>.Error($"Error retrieving machine recipes: {ex.Message}");
        }
    }
}