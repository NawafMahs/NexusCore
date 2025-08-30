using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Query.Application.MachineRecipe.Queries;
using NexusCore.Query.QueriesModel.MachineRecipe;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.MachineRecipe.Handlers;

/// <summary>
/// Handler for processing GetMachineRecipeByIdQuery requests.
/// </summary>
internal class GetMachineRecipeByIdQueryHandler : IRequestHandler<GetMachineRecipeByIdQuery, Result<MachineRecipeQueryModel>>
{
    private readonly IRecipeExecutionReadOnlyRepository _repository;

    public GetMachineRecipeByIdQueryHandler(IRecipeExecutionReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<MachineRecipeQueryModel>> Handle(GetMachineRecipeByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var recipeExecution = await _repository.GetAsync(
                predicate: re => re.Id == request.Id,
                selector: re => new MachineRecipeQueryModel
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

            if (recipeExecution == null)
            {
                return Result<MachineRecipeQueryModel>.NotFound($"Machine recipe with ID {request.Id} not found.");
            }

            return Result<MachineRecipeQueryModel>.Success(recipeExecution, Resources.SuccessMessages.Retrieved);
        }
        catch (Exception ex)
        {
            return Result<MachineRecipeQueryModel>.Error($"Error retrieving machine recipe: {ex.Message}");
        }
    }
}