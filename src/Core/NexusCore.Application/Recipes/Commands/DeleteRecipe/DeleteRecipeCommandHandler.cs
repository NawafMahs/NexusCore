using Microsoft.Extensions.Logging;
using MediatR;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Utilities;
using NexusCore.Domain.Messaging.Models.Recipe;
using System.Linq;

namespace NexusCore.Application.Recipes.Commands.DeleteRecipe;

/// <summary>
/// Handler for deleting a recipe with RabbitMQ integration.
/// </summary>
public sealed class DeleteRecipeCommandHandler : IRequestHandler<DeleteRecipeCommand, Result>
{
    private readonly IRecipeReadOnlyRepository _recipeReadOnlyRepository;
    private readonly IRecipeWriteOnlyRepository _recipeWriteOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRecipeMessagingService _recipeMessagingService;
    private readonly ILogger<DeleteRecipeCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteRecipeCommandHandler"/> class.
    /// </summary>
    /// <param name="recipeReadOnlyRepository">The recipe read-only repository.</param>
    /// <param name="recipeWriteOnlyRepository">The recipe write-only repository.</param>
    /// <param name="unitOfWork">The unit of work.</param>
    /// <param name="recipeMessagingService">The recipe messaging service.</param>
    /// <param name="logger">The logger.</param>
    public DeleteRecipeCommandHandler(
        IRecipeReadOnlyRepository recipeReadOnlyRepository,
        IRecipeWriteOnlyRepository recipeWriteOnlyRepository,
        IUnitOfWork unitOfWork,
        IRecipeMessagingService recipeMessagingService,
        ILogger<DeleteRecipeCommandHandler> logger)
    {
        _recipeReadOnlyRepository = recipeReadOnlyRepository ?? throw new ArgumentNullException(nameof(recipeReadOnlyRepository));
        _recipeWriteOnlyRepository = recipeWriteOnlyRepository ?? throw new ArgumentNullException(nameof(recipeWriteOnlyRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _recipeMessagingService = recipeMessagingService ?? throw new ArgumentNullException(nameof(recipeMessagingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result> Handle(DeleteRecipeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting recipe deletion process for recipe {RecipeRef}", request.RecipeRef);

            // Get existing recipe
            var recipe = await _recipeReadOnlyRepository.GetByIdAsync(request.RecipeRef);
            if (recipe == null)
            {
                return Result.Error($"Recipe with ID '{request.RecipeRef}' not found.");
            }

            _logger.LogInformation("Recipe found, sending deletion command to machine {MachineRef} via messaging service", recipe.MachineRef);

            // Create delete message
            var deleteMessage = new DeleteRecipeEventMessage
            {
                MessageId = Guid.NewGuid().ToString(),
                Timestamp = DateTime.UtcNow,
                MachineId = recipe.MachineRef.ToString(),
                RecipeRef = recipe.Id,
                MachineRef = recipe.MachineRef,
                InitiatedBy = "System", // TODO: Get from current user context
                CommandType = "DELETE_RECIPE",
                Code = recipe.Code
            };

            // Send deletion command to machine via messaging service
            var responseResult = await _recipeMessagingService.SendDeleteRecipeAsync(
                recipe.MachineRef.ToString(),
                deleteMessage,
                "System",
                cancellationToken);

            if (!responseResult.IsSuccess)
            {
                return Result.Error(responseResult.Errors.FirstOrDefault() ?? "Unknown error");
            }

            var machineResponse = responseResult.Value!;
            if (!machineResponse.Success)
            {
                _logger.LogWarning("Machine rejected recipe deletion: {ErrorMessage}", machineResponse.ErrorMessage);
                return Result.Error(machineResponse.ErrorMessage ?? "Machine rejected the recipe deletion.");
            }

            _logger.LogInformation("Machine accepted recipe deletion, removing from database");

            // Machine accepted the deletion, remove from database
            _recipeWriteOnlyRepository.Remove(recipe);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Recipe deleted successfully. ID: {RecipeId}, Name: {RecipeName}, Code: {RecipeCode}", 
                recipe.Id.ToString(), recipe.Name, recipe.Code);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete recipe with ID: {RecipeRef}", request.RecipeRef);
            return Result.Error("An error occurred while deleting the recipe.");
        }
    }
}