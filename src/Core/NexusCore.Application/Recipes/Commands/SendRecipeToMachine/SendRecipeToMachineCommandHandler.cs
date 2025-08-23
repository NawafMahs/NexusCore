using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.SharedKernel;
using NexusCore.Utilities;



namespace NexusCore.Application.Recipes.Commands.SendRecipeToMachine;

/// <summary>
/// Handler for sending a recipe to a machine.
/// </summary>
//public sealed class SendRecipeToMachineCommandHandler : ICommandHandler<SendRecipeToMachineCommand>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly IMachineMessagingService _messagingService;
//    private readonly ILogger<SendRecipeToMachineCommandHandler> _logger;

//    /// <summary>
//    /// Initializes a new instance of the <see cref="SendRecipeToMachineCommandHandler"/> class.
//    /// </summary>
//    /// <param name="unitOfWork">The unit of work.</param>
//    /// <param name="messagingService">The messaging service.</param>
//    /// <param name="logger">The logger.</param>
//    public SendRecipeToMachineCommandHandler(
//        IUnitOfWork unitOfWork,
//        IMachineMessagingService messagingService,
//        ILogger<SendRecipeToMachineCommandHandler> logger)
//    {
//        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
//        _messagingService = messagingService ?? throw new ArgumentNullException(nameof(messagingService));
//        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//    }

//    /// <inheritdoc />
//    public async Task<Result> Handle(SendRecipeToMachineCommand request, CancellationToken cancellationToken)
//    {
//        try
//        {
//            // Get the recipe
//            var recipe = await _unitOfWork.Recipes.GetByIdAsync(request.RecipeId, cancellationToken);
//            if (recipe == null)
//            {
//                return Result.Conflict($"Recipe with ID {request.RecipeId} not found.");
//            }

//            // Check if recipe is approved
//            if (!recipe.IsApproved)
//            {
//                return Result.Conflict("Recipe must be approved before sending to machine.");
//            }

//            // Get the machine
//            var machine = await _unitOfWork.Machines.FirstOrDefaultAsync(
//                m => m.SerialNumber == request.MachineId,
//                cancellationToken);

//            if (machine == null)
//            {
//                return Result.Conflict($"Machine with ID {request.MachineId} not found.");
//            }

//            // Create recipe command for the machine
//            var recipeCommand = new
//            {
//                RecipeId = recipe.Id,
//                RecipeCode = recipe.Code,
//                RecipeName = recipe.Name,
//                TankTemperature = recipe.TankTemperature,
//                FountainTemperature = recipe.FountainTemperature,
//                MixerSpeed = recipe.MixerSpeed,
//                FountainEnabled = recipe.FountainEnabled,
//                MoldHeaterTemperature = recipe.MoldHeaterTemperature,
//                VibrationIntensity = recipe.VibrationIntensity,
//                VibrationHeaterTemperature = recipe.VibrationHeaterTemperature,
//                PedalEnabled = recipe.PedalEnabled,
//                PedalOnTimerSeconds = recipe.PedalOnTimerSeconds,
//                PedalPiggyRotation = recipe.PedalPiggyRotation,
//                HeatingGoal = recipe.HeatingGoal,
//                CoolingGoal = recipe.CoolingGoal,
//                PouringGoal = recipe.PouringGoal,
//                TemperatureTolerance = recipe.TemperatureTolerance,
//                EstimatedCycleTimeMinutes = recipe.EstimatedCycleTimeMinutes
//            };

//            // Send command to machine via RabbitMQ
//            await _messagingService.SendCommandAsync(
//                request.MachineId,
//                "LOAD_RECIPE",
//                new Dictionary<string, object> { { "recipe", recipeCommand } },
//                request.InitiatedBy);

//            _logger.LogInformation(LogMessages.RecipeManagement.RecipeSentToMachine, recipe.Id, recipe.Name, request.MachineId, request.InitiatedBy);

//            return Result.Success();
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, LogMessages.RecipeManagement.RecipeSendingToMachineFailed, request.RecipeId, request.MachineId);
//            return Result.Conflict("An error occurred while sending the recipe to the machine.");
//        }
//    }
//}
