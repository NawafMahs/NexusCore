using Microsoft.Extensions.Logging;
using MediatR;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Application.Recipes.Responses;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Domain.Messaging.Models.Recipe;

namespace NexusCore.Application.Recipes.Queries.GetRecipeByRef;

/// <summary>
/// Handler for getting a recipe by reference with RabbitMQ integration.
/// </summary>
public sealed class GetRecipeByRefQueryHandler : IRequestHandler<GetRecipeByRefQuery, Result<RecipeResponse>>
{
    private readonly IRecipeReadOnlyRepository _recipeReadOnlyRepository;
    private readonly IRecipeMessagingService _recipeMessagingService;
    private readonly ILogger<GetRecipeByRefQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetRecipeByRefQueryHandler"/> class.
    /// </summary>
    /// <param name="recipeReadOnlyRepository">The recipe read-only repository.</param>
    /// <param name="recipeMessagingService">The recipe messaging service.</param>
    /// <param name="logger">The logger.</param>
    public GetRecipeByRefQueryHandler(
        IRecipeReadOnlyRepository recipeReadOnlyRepository,
        IRecipeMessagingService recipeMessagingService,
        ILogger<GetRecipeByRefQueryHandler> logger)
    {
        _recipeReadOnlyRepository = recipeReadOnlyRepository ?? throw new ArgumentNullException(nameof(recipeReadOnlyRepository));
        _recipeMessagingService = recipeMessagingService ?? throw new ArgumentNullException(nameof(recipeMessagingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<RecipeResponse>> Handle(GetRecipeByRefQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Getting recipe by reference {RecipeRef}", request.RecipeRef);

            // Get recipe from database first
            var recipe = await _recipeReadOnlyRepository.GetByIdAsync(request.RecipeRef);
            if (recipe == null)
            {
                return Result<RecipeResponse>.Error($"Recipe with ID '{request.RecipeRef}' not found.");
            }

            // Try to get latest data from machine
            try
            {
                _logger.LogInformation("Attempting to get fresh recipe data from machine {MachineRef}", recipe.MachineRef);

                var getMessage = new GetRecipeEventMessage
                {
                    MessageId = Guid.NewGuid().ToString(),
                    Timestamp = DateTime.UtcNow,
                    MachineId = recipe.MachineRef.ToString(),
                    RecipeRef = recipe.Id,
                    MachineRef = recipe.MachineRef,
                    InitiatedBy = "System",
                    CommandType = "GET_RECIPE",
                    Code = recipe.Code
                };

                var responseResult = await _recipeMessagingService.SendGetRecipeAsync(
                    recipe.MachineRef.ToString(),
                    getMessage,
                    "System",
                    cancellationToken);

                if (responseResult.IsSuccess && responseResult.Value!.Success)
                {
                    _logger.LogInformation("Successfully retrieved recipe from machine");
                    // Use machine data if available
                    var machineRecipe = responseResult.Value.Recipe;
                    if (machineRecipe != null)
                    {
                        return Result<RecipeResponse>.Success(new RecipeResponse(machineRecipe));
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to get recipe from machine, using database version: {Error}", 
                        string.Join(";", responseResult.Errors ?? new List<string>()));
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error getting recipe from machine, using database version");
            }

            // Fallback to database version
            _logger.LogInformation("Using database version of recipe {RecipeRef}", request.RecipeRef);
            return Result<RecipeResponse>.Success(new RecipeResponse(recipe));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get recipe with ID: {RecipeRef}", request.RecipeRef);
            return Result<RecipeResponse>.Error("An error occurred while retrieving the recipe.");
        }
    }
}