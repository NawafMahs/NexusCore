using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Query.Application.MachineRecipe.Queries;
using NexusCore.Query.QueriesModel.MachineRecipe;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.MachineRecipe.Handlers;

/// <summary>
/// Handler for processing GetRecipesByMachineQuery requests.
/// </summary>
internal class GetRecipesByMachineQueryHandler : IRequestHandler<GetRecipesByMachineQuery, Result<IEnumerable<MachineRecipeQueryModel>>>
{
    private readonly IRecipeExecutionReadOnlyRepository _repository;

    public GetRecipesByMachineQueryHandler(IRecipeExecutionReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<IEnumerable<MachineRecipeQueryModel>>> Handle(GetRecipesByMachineQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Find machine by machine ID (assuming it's serial number)
            var recipeExecutions = await _repository.GetAllAsync(cancellationToken: cancellationToken);
            
            var machineRecipes = recipeExecutions
                .Where(re => re.Machine.SerialNumber == request.MachineId)
                .Select(re => new MachineRecipeQueryModel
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
                })
                .ToList();

            return Result<IEnumerable<MachineRecipeQueryModel>>.Success(machineRecipes, Resources.SuccessMessages.RetrievedMultiple);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<MachineRecipeQueryModel>>.Error($"Error retrieving recipes for machine {request.MachineId}: {ex.Message}");
        }
    }
}