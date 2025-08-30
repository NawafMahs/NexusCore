using Microsoft.Extensions.Logging;
using MediatR;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Application.Recipes.Responses;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Utilities;
using NexusCore.Domain.Messaging.Models.Recipe;
using System.Linq;

namespace NexusCore.Application.Recipes.Commands.CreateRecipe;

/// <summary>
/// Handler for creating a new recipe with RabbitMQ integration.
/// </summary>
public sealed class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, Result<CreatedRecipeResponse>>
{
    private readonly IRecipeReadOnlyRepository _recipeReadOnlyRepository;
    private readonly IRecipeWriteOnlyRepository _recipeWriteOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRecipeMessagingService _recipeMessagingService;
    private readonly ILogger<CreateRecipeCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRecipeCommandHandler"/> class.
    /// </summary>
    /// <param name="recipeReadOnlyRepository">The recipe read-only repository.</param>
    /// <param name="recipeWriteOnlyRepository">The recipe write-only repository.</param>
    /// <param name="unitOfWork">The unit of work.</param>
    /// <param name="recipeMessagingService">The recipe messaging service.</param>
    /// <param name="logger">The logger.</param>
    public CreateRecipeCommandHandler(
        IRecipeReadOnlyRepository recipeReadOnlyRepository,
        IRecipeWriteOnlyRepository recipeWriteOnlyRepository,
        IUnitOfWork unitOfWork,
        IRecipeMessagingService recipeMessagingService,
        ILogger<CreateRecipeCommandHandler> logger)
    {
        _recipeReadOnlyRepository = recipeReadOnlyRepository ?? throw new ArgumentNullException(nameof(recipeReadOnlyRepository));
        _recipeWriteOnlyRepository = recipeWriteOnlyRepository ?? throw new ArgumentNullException(nameof(recipeWriteOnlyRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _recipeMessagingService = recipeMessagingService ?? throw new ArgumentNullException(nameof(recipeMessagingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<CreatedRecipeResponse>> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting recipe creation process for machine {MachineRef}, code: {RecipeCode}", 
                request.MachineRef, request.Code);

            // Check if recipe code already exists for the machine
            var exists = await _recipeReadOnlyRepository.ExistsByCodeAsync(
                request.MachineRef, 
                request.Code, 
                cancellationToken);

            if (exists)
            {
                return Result<CreatedRecipeResponse>.Error($"Recipe with code '{request.Code}' already exists for this machine.");
            }

            // Create new recipe using factory method (without CompanyRef)
            var recipe = Recipe.Create(
                request.Name,
                request.Code,
                request.HeatingTemp,
                request.CoolingTemp,
                request.PouringTemp,
                request.MachineRef,
                request.Description);

            _logger.LogInformation("Recipe domain entity created, now sending to machine {MachineRef} via RabbitMQ", 
                request.MachineRef);

            // Create RabbitMQ message
            var createMessage = new CreateRecipeEventMessage
            {
                MessageId = Guid.NewGuid().ToString(),
                Timestamp = DateTime.UtcNow,
                MachineId = recipe.MachineRef.ToString(),
                RecipeRef = recipe.Id,
                MachineRef = recipe.MachineRef,
                InitiatedBy = "System", // TODO: Get from current user context
                CommandType = "CREATE_RECIPE",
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

            // Send recipe to machine via messaging service
            var responseResult = await _recipeMessagingService.SendCreateRecipeAsync(
                recipe.MachineRef.ToString(),
                createMessage,
                "System",
                cancellationToken);

            if (!responseResult.IsSuccess)
            {
                return Result<CreatedRecipeResponse>.Error(responseResult.Errors.FirstOrDefault() ?? "Unknown error");
            }

            var machineResponse = responseResult.Value!;
            if (!machineResponse.Success)
            {
                _logger.LogWarning("Machine rejected recipe creation: {ErrorMessage}", machineResponse.ErrorMessage);
                return Result<CreatedRecipeResponse>.Error(
                    machineResponse.ErrorMessage ?? "Machine rejected the recipe creation.");
            }

            _logger.LogInformation("Machine accepted recipe, persisting to database");

            // Machine accepted the recipe, persist to database
            _recipeWriteOnlyRepository.Add(recipe);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Recipe created successfully. ID: {RecipeId}, Name: {RecipeName}, Code: {RecipeCode}", 
                recipe.Id.ToString(), recipe.Name, recipe.Code);

            return Result<CreatedRecipeResponse>.Success(
                new CreatedRecipeResponse(recipe.Id));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create recipe with code: {RecipeCode}", request.Code);
            return Result<CreatedRecipeResponse>.Error("An error occurred while creating the recipe.");
        }
    }
}
