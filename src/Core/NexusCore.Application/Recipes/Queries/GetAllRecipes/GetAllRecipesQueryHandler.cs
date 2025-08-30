using Microsoft.Extensions.Logging;
using MediatR;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Application.Recipes.Responses;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Domain.Messaging.Models.Recipe;

namespace NexusCore.Application.Recipes.Queries.GetAllRecipes;

/// <summary>
/// Handler for getting all recipes with RabbitMQ integration.
/// </summary>
public sealed class GetAllRecipesQueryHandler : IRequestHandler<GetAllRecipesQuery, Result<List<RecipeResponse>>>
{
    private readonly IRecipeReadOnlyRepository _recipeReadOnlyRepository;
    private readonly IRecipeMessagingService _recipeMessagingService;
    private readonly ILogger<GetAllRecipesQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllRecipesQueryHandler"/> class.
    /// </summary>
    /// <param name="recipeReadOnlyRepository">The recipe read-only repository.</param>
    /// <param name="recipeMessagingService">The recipe messaging service.</param>
    /// <param name="logger">The logger.</param>
    public GetAllRecipesQueryHandler(
        IRecipeReadOnlyRepository recipeReadOnlyRepository,
        IRecipeMessagingService recipeMessagingService,
        ILogger<GetAllRecipesQueryHandler> logger)
    {
        _recipeReadOnlyRepository = recipeReadOnlyRepository ?? throw new ArgumentNullException(nameof(recipeReadOnlyRepository));
        _recipeMessagingService = recipeMessagingService ?? throw new ArgumentNullException(nameof(recipeMessagingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<List<RecipeResponse>>> Handle(GetAllRecipesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Getting all recipes with machine sync for machine {MachineRef}", request.MachineRef);

            // Get recipes from database
            var recipes = await _recipeReadOnlyRepository.GetByMachineAsync(request.MachineRef, cancellationToken);
            
            // If there are recipes, try to get latest data from machine
            if (recipes.Any())
            {
                try
                {
                    _logger.LogInformation("Attempting to get fresh recipe data from machine {MachineRef}", request.MachineRef);

                    var getMessage = new GetAllRecipesEventMessage
                    {
                        MessageId = Guid.NewGuid().ToString(),
                        Timestamp = DateTime.UtcNow,
                        MachineId = request.MachineRef.ToString(),
                        RecipeRef = Guid.Empty, // Not applicable for get all
                        MachineRef = request.MachineRef,
                        InitiatedBy = "System",
                        CommandType = "GET_ALL_RECIPES",
                        ActiveOnly = false
                    };

                    var responseResult = await _recipeMessagingService.SendGetAllRecipesAsync(
                        request.MachineRef.ToString(),
                        getMessage,
                        "System",
                        cancellationToken);

                    if (responseResult.IsSuccess && responseResult.Value!.Success)
                    {
                        _logger.LogInformation("Successfully retrieved {Count} recipes from machine", 
                            responseResult.Value.Recipes?.Count ?? 0);
                        
                        // Use machine data if available
                        var machineRecipes = responseResult.Value.Recipes;
                        if (machineRecipes != null && machineRecipes.Any())
                        {
                            var responseList = machineRecipes.Select(r => new RecipeResponse(r)).ToList();
                            return Result<List<RecipeResponse>>.Success(responseList);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Failed to get recipes from machine, using database versions: {Error}", 
                            string.Join(";", responseResult.Errors ?? new List<string>()));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error getting recipes from machine, using database versions");
                }
            }

            // Fallback to database versions
            _logger.LogInformation("Using database versions of recipes for machine {MachineRef}", request.MachineRef);
            var recipeResponses = recipes.Select(r => new RecipeResponse(r)).ToList();
            return Result<List<RecipeResponse>>.Success(recipeResponses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get recipes for machine: {MachineRef}", request.MachineRef);
            return Result<List<RecipeResponse>>.Error("An error occurred while retrieving recipes.");
        }
    }
}
