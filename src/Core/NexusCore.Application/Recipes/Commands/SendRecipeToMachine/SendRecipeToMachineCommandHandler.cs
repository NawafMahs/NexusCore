using Microsoft.Extensions.Logging;
using MediatR;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Messaging.Models.Recipe;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Domain.Repositories.Machines;
using System.Linq;

namespace NexusCore.Application.Recipes.Commands.SendRecipeToMachine;

/// <summary>
/// Handler for sending a recipe to a machine.
/// </summary>
public sealed class SendRecipeToMachineCommandHandler : IRequestHandler<SendRecipeToMachineCommand, Result>
{
    private readonly IRecipeReadOnlyRepository _recipeRepository;
    private readonly IMachineReadOnlyRepository _machineRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRecipeMessagingService _recipeMessagingService;
    private readonly ILogger<SendRecipeToMachineCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SendRecipeToMachineCommandHandler"/> class.
    /// </summary>
    /// <param name="recipeRepository">The recipe repository.</param>
    /// <param name="machineRepository">The machine repository.</param>
    /// <param name="unitOfWork">The unit of work.</param>
    /// <param name="recipeMessagingService">The recipe messaging service.</param>
    /// <param name="logger">The logger.</param>
    public SendRecipeToMachineCommandHandler(
        IRecipeReadOnlyRepository recipeRepository,
        IMachineReadOnlyRepository machineRepository,
        IUnitOfWork unitOfWork,
        IRecipeMessagingService recipeMessagingService,
        ILogger<SendRecipeToMachineCommandHandler> logger)
    {
        _recipeRepository = recipeRepository ?? throw new ArgumentNullException(nameof(recipeRepository));
        _machineRepository = machineRepository ?? throw new ArgumentNullException(nameof(machineRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _recipeMessagingService = recipeMessagingService ?? throw new ArgumentNullException(nameof(recipeMessagingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result> Handle(SendRecipeToMachineCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Get the recipe
            var recipe = await _recipeRepository.GetByIdAsync(request.RecipeId);
            if (recipe == null)
            {
                return Result.Conflict($"Recipe with ID {request.RecipeId} not found.");
            }

            // Check if recipe is approved
            if (!recipe.IsApproved)
            {
                return Result.Conflict("Recipe must be approved before sending to machine.");
            }

            // Get the machine
            var machine = await _machineRepository.GetAsync(m => m.SerialNumber == request.MachineId);
            if (machine == null)
            {
                return Result.Conflict($"Machine with ID {request.MachineId} not found.");
            }

            // Create recipe message for the machine
            var recipeMessage = new UpdateRecipeEventMessage
            {
                MessageId = Guid.NewGuid().ToString(),
                Timestamp = DateTime.UtcNow,
                MachineId = machine.Id.ToString(),
                RecipeRef = recipe.Id,
                MachineRef = machine.Id,
                InitiatedBy = request.InitiatedBy,
                CommandType = "UPDATE_RECIPE",
                Name = recipe.Name,
                Code = recipe.Code,
                Description = recipe.Description,
                HeatingTemperature = recipe.HeatingTemperature,
                CoolingTemperature = recipe.CoolingTemperature,
                PouringTemperature = recipe.PouringTemperature,
                TankTemperature = recipe.TankTemperature,
                FountainTemperature = recipe.FountainTemperature,
                MixerSpeed = recipe.MixerSpeed,
                FountainEnabled = recipe.FountainEnabled,
                MoldHeaterTemperature = recipe.MoldHeaterTemperature,
                VibrationIntensity = recipe.VibrationIntensity,
                VibrationHeaterTemperature = recipe.VibrationHeaterTemperature,
                PedalEnabled = recipe.PedalEnabled,
                PedalOnTimerSeconds = recipe.PedalOnTimerSeconds,
                PedalPiggyRotation = recipe.PedalPiggyRotation,
                HeatingGoal = recipe.HeatingGoal,
                CoolingGoal = recipe.CoolingGoal,
                PouringGoal = recipe.PouringGoal,
                EstimatedCycleTimeMinutes = recipe.EstimatedCycleTimeMinutes,
                IsActive = recipe.IsActive
            };

            // Send command to machine via RabbitMQ
            var responseResult = await _recipeMessagingService.SendUpdateRecipeAsync(
                machine.Id.ToString(),
                recipeMessage,
                request.InitiatedBy,
                cancellationToken);

            if (!responseResult.IsSuccess)
            {
                _logger.LogError("An error occurred while sending recipe {RecipeId} to machine {MachineId}", 
                    request.RecipeId, request.MachineId);
                return Result.Conflict(responseResult.Errors.FirstOrDefault() ?? "An error occurred while sending the recipe to the machine.");
            }

            var machineResponse = responseResult.Value!;
            if (!machineResponse.Success)
            {
                _logger.LogWarning("Machine rejected recipe update: {ErrorMessage}", machineResponse.ErrorMessage);
                return Result.Conflict(machineResponse.ErrorMessage ?? "Machine rejected the recipe update.");
            }

            _logger.LogInformation("Recipe {RecipeId} ({RecipeName}) sent to machine {MachineId} by {InitiatedBy}", 
                recipe.Id, recipe.Name, request.MachineId, request.InitiatedBy);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while sending recipe {RecipeId} to machine {MachineId}", 
                request.RecipeId, request.MachineId);
            return Result.Conflict("An error occurred while sending the recipe to the machine.");
        }
    }
}