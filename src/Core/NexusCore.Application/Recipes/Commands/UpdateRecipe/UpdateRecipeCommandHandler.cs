using Microsoft.Extensions.Logging;
using MediatR;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Utilities;
using NexusCore.Domain.Messaging.Models.Recipe;
using System.Linq;

namespace NexusCore.Application.Recipes.Commands.UpdateRecipe;

/// <summary>
/// Handler for updating an existing recipe with RabbitMQ integration.
/// </summary>
public sealed class UpdateRecipeCommandHandler : IRequestHandler<UpdateRecipeCommand, Result>
{
    private readonly IRecipeReadOnlyRepository _recipeReadOnlyRepository;
    private readonly IRecipeWriteOnlyRepository _recipeWriteOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRecipeMessagingService _recipeMessagingService;
    private readonly ILogger<UpdateRecipeCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRecipeCommandHandler"/> class.
    /// </summary>
    /// <param name="recipeReadOnlyRepository">The recipe read-only repository.</param>
    /// <param name="recipeWriteOnlyRepository">The recipe write-only repository.</param>
    /// <param name="unitOfWork">The unit of work.</param>
    /// <param name="recipeMessagingService">The recipe messaging service.</param>
    /// <param name="logger">The logger.</param>
    public UpdateRecipeCommandHandler(
        IRecipeReadOnlyRepository recipeReadOnlyRepository,
        IRecipeWriteOnlyRepository recipeWriteOnlyRepository,
        IUnitOfWork unitOfWork,
        IRecipeMessagingService recipeMessagingService,
        ILogger<UpdateRecipeCommandHandler> logger)
    {
        _recipeReadOnlyRepository = recipeReadOnlyRepository ?? throw new ArgumentNullException(nameof(recipeReadOnlyRepository));
        _recipeWriteOnlyRepository = recipeWriteOnlyRepository ?? throw new ArgumentNullException(nameof(recipeWriteOnlyRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _recipeMessagingService = recipeMessagingService ?? throw new ArgumentNullException(nameof(recipeMessagingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result> Handle(UpdateRecipeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting recipe update process for recipe {RecipeId}", request.Id);

            // Get existing recipe
            var recipe = await _recipeReadOnlyRepository.GetByIdAsync(request.Id);
            if (recipe == null)
            {
                return Result.Error($"Recipe with ID '{request.Id}' not found.");
            }

            _logger.LogInformation("Recipe found, sending update to machine {MachineRef} via messaging service", recipe.MachineRef);

            // Create update message
            var updateMessage = new UpdateRecipeEventMessage
            {
                MessageId = Guid.NewGuid().ToString(),
                Timestamp = DateTime.UtcNow,
                MachineId = recipe.MachineRef.ToString(),
                RecipeRef = recipe.Id,
                MachineRef = recipe.MachineRef,
                InitiatedBy = "System", // TODO: Get from current user context
                CommandType = "UPDATE_RECIPE",
                Name = request.Name,
                Code = request.Code,
                Description = request.Description,
                HeatingTemperature = recipe.HeatingTemperature,
                CoolingTemperature = recipe.CoolingTemperature,
                PouringTemperature = recipe.PouringTemperature,
                TankTemperature = request.TankTemperature,
                FountainTemperature = request.FountainTemperature,
                MixerSpeed = request.MixerSpeed,
                FountainEnabled = request.FountainEnabled,
                MoldHeaterTemperature = request.MoldHeaterTemperature,
                VibrationIntensity = request.VibrationIntensity,
                VibrationHeaterTemperature = request.VibrationHeaterTemperature,
                PedalEnabled = request.PedalEnabled,
                PedalOnTimerSeconds = 0, // TODO: Add to command
                PedalPiggyRotation = 0, // TODO: Add to command
                HeatingGoal = recipe.HeatingGoal,
                CoolingGoal = recipe.CoolingGoal,
                PouringGoal = recipe.PouringGoal,
                EstimatedCycleTimeMinutes = recipe.EstimatedCycleTimeMinutes,
                IsActive = recipe.IsActive
            };

            // Send update to machine via messaging service
            var responseResult = await _recipeMessagingService.SendUpdateRecipeAsync(
                recipe.MachineRef.ToString(),
                updateMessage,
                "System",
                cancellationToken);

            if (!responseResult.IsSuccess)
            {
                return Result.Error(responseResult.Errors.FirstOrDefault() ?? "Unknown error");
            }

            var machineResponse = responseResult.Value!;
            if (!machineResponse.Success)
            {
                _logger.LogWarning("Machine rejected recipe update: {ErrorMessage}", machineResponse.ErrorMessage);
                return Result.Error(machineResponse.ErrorMessage ?? "Machine rejected the recipe update.");
            }

            _logger.LogInformation("Machine accepted recipe update, persisting to database");

            // Machine accepted the update, persist to database
            UpdateRecipeFromCommand(recipe, request);
            _recipeWriteOnlyRepository.Update(recipe);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Recipe updated successfully. ID: {RecipeId}, Name: {RecipeName}, Code: {RecipeCode}", 
                recipe.Id.ToString(), recipe.Name, recipe.Code);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update recipe with ID: {RecipeId}", request.Id);
            return Result.Error("An error occurred while updating the recipe.");
        }
    }

    /// <summary>
    /// Updates the recipe entity from the command.
    /// </summary>
    private static void UpdateRecipeFromCommand(Recipe recipe, UpdateRecipeCommand request)
    {
        recipe.SetName(request.Name);
        recipe.SetCode(request.Code);
        recipe.SetDescription(request.Description);
        
        // Update chocolate tempering parameters
        recipe.SetChocolateTemperingParameters(
            request.TankTemperature,
            request.FountainTemperature,
            request.MixerSpeed,
            request.FountainEnabled,
            request.MoldHeaterTemperature,
            request.VibrationIntensity,
            request.VibrationHeaterTemperature,
            request.PedalEnabled,
            0, // PedalOnTimer - TODO: Add to command
            0, // PedalPiggyRotation - TODO: Add to command
            recipe.HeatingGoal,
            recipe.CoolingGoal,
            recipe.PouringGoal);
    }
}