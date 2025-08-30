using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;

namespace NexusCore.Query.Application.Recipes.Queries.GetRecipe;

/// <summary>
/// Handler for the <see cref="GetRecipeQuery"/> to retrieve a specific recipe by ID.
/// </summary>
internal class GetRecipeQueryHandler : IRequestHandler<GetRecipeQuery, Result<Recipe>>
{
    private readonly IRecipeReadOnlyRepository _repository;

    public GetRecipeQueryHandler(IRecipeReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<Recipe>> Handle(GetRecipeQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var recipe = await _repository.GetByIdAsync(request.Id);
            
            if (recipe == null)
            {
                return Result<Recipe>.NotFound($"Recipe with ID {request.Id} not found.");
            }

            return Result<Recipe>.Success(recipe);
        }
        catch (Exception ex)
        {
            return Result<Recipe>.Error($"Error retrieving recipe: {ex.Message}");
        }
    }
}
