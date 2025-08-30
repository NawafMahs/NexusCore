using Microsoft.Extensions.Logging;
using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;

namespace NexusCore.Application.Recipes.Queries.GetRecipe;

/// <summary>
/// Handler for getting a recipe by its ID.
/// </summary>
public sealed class GetRecipeQueryHandler : IRequestHandler<GetRecipeQuery, Result<Recipe>>
{
    private readonly IRecipeReadOnlyRepository _recipeReadOnlyRepository;
    private readonly ILogger<GetRecipeQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetRecipeQueryHandler"/> class.
    /// </summary>
    /// <param name="recipeReadOnlyRepository">The recipe read-only repository.</param>
    /// <param name="logger">The logger.</param>
    public GetRecipeQueryHandler(
        IRecipeReadOnlyRepository recipeReadOnlyRepository,
        ILogger<GetRecipeQueryHandler> logger)
    {
        _recipeReadOnlyRepository = recipeReadOnlyRepository ?? throw new ArgumentNullException(nameof(recipeReadOnlyRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<Recipe>> Handle(GetRecipeQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get the recipe by ID
            var recipe = await _recipeReadOnlyRepository.GetByIdAsync(request.Id);
            if (recipe == null)
            {
                return Result.NotFound($"Recipe with ID '{request.Id}' not found.");
            }

            _logger.LogDebug("Recipe retrieved successfully. ID: {RecipeId}, Name: {RecipeName}", 
                recipe.Id, recipe.Name);

            return Result.Success(recipe);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve recipe with ID: {RecipeId}", request.Id);
            return Result.Error("An error occurred while retrieving the recipe.");
        }
    }
}
