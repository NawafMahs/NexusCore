using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Domain.Common.Interfaces;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Recipes;

namespace NexusCore.Application.Recipes.Commands;

/// <summary>
/// Handler for processing CreateRecipeCommand requests with Machine integration.
/// </summary>
internal class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, Result<Guid>>
{
    private readonly IRecipeWriteOnlyRepository _repository;
    private readonly IRecipeReadOnlyRepository _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateRecipeCommand> _validator;
    private readonly IRecipeMachineIntegrationService _machineIntegrationService;
    private readonly ILogger<CreateRecipeCommandHandler> _logger;

    public CreateRecipeCommandHandler(
        IRecipeWriteOnlyRepository repository,
        IRecipeReadOnlyRepository readRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateRecipeCommand> validator,
        IRecipeMachineIntegrationService machineIntegrationService,
        ILogger<CreateRecipeCommandHandler> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _readRepository = readRepository ?? throw new ArgumentNullException(nameof(readRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _machineIntegrationService = machineIntegrationService ?? throw new ArgumentNullException(nameof(machineIntegrationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<Guid>> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("🔄 Processing CreateRecipeCommand for Recipe {RecipeCode}", request.Code);

        // Validate the command
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result<Guid>.Error($"Validation failed: {errors}");
        }

        try
        {
            // Check if a recipe with the same code already exists
            if (await _readRepository.ExistsByCodeAsync(request.Code))
            {
                return Result<Guid>.Error($"A recipe with the code '{request.Code}' already exists.");
            }

            // Check if a recipe with the same name already exists
            if (await _readRepository.ExistsByNameAsync(request.Name))
            {
                return Result<Guid>.Error($"A recipe with the name '{request.Name}' already exists.");
            }

            // Create new recipe using the factory method
            var recipe = Recipe.Create(
                request.Name,
                request.Code,
                request.Description ?? string.Empty,
                request.TargetMachineId,
                request.CreatedBy);

            // Set optional parameters if provided
            if (request.HeatingGoal.HasValue && request.CoolingGoal.HasValue && request.PouringGoal.HasValue)
            {
                recipe.SetTemperatures(request.HeatingGoal.Value, request.CoolingGoal.Value, request.PouringGoal.Value);
            }

            if (request.MixerSpeed.HasValue || request.VibrationIntensity.HasValue)
            {
                // Use SetChocolateTemperingParameters for comprehensive parameter setting
                recipe.SetChocolateTemperingParameters(
                    recipe.TankTemperature, // tankTemp
                    recipe.FountainTemperature, // fountainTemp
                    request.MixerSpeed ?? recipe.MixerSpeed, // mixerSpeed
                    recipe.FountainEnabled, // fountainEnabled
                    recipe.MoldHeaterTemperature, // moldHeaterTemp
                    request.VibrationIntensity ?? recipe.VibrationIntensity, // vibrationIntensity
                    recipe.VibrationHeaterTemperature, // vibrationHeaterTemp
                    recipe.PedalEnabled, // pedalEnabled
                    recipe.PedalOnTimerSeconds, // pedalOnTimer
                    recipe.PedalPiggyRotation, // pedalPiggyRotation
                    request.HeatingGoal ?? recipe.HeatingGoal, // heatingGoal
                    request.CoolingGoal ?? recipe.CoolingGoal, // coolingGoal
                    request.PouringGoal ?? recipe.PouringGoal // pouringGoal
                );
            }

            if (request.TemperatureTolerance.HasValue)
                recipe.SetTemperatureTolerance(request.TemperatureTolerance.Value);

            // Add recipe steps
            foreach (var stepDto in request.Steps.OrderBy(s => s.StepNumber))
            {
                recipe.AddStep(
                    stepDto.StepNumber,
                    stepDto.Description,
                    stepDto.DurationMinutes,
                    stepDto.TargetTemperature,
                    stepDto.MachineId);
            }

            // Handle Machine integration if enabled
            if (request.EnableMachineIntegration)
            {
                _logger.LogInformation("🔗 Starting Machine integration for Recipe {RecipeCode}", request.Code);

                var integrationResult = await _machineIntegrationService.IntegrateRecipeWithMachineAsync(
                    recipe, 
                    request.CreatedBy, 
                    cancellationToken);

                if (!integrationResult.Success)
                {
                    _logger.LogError("❌ Machine integration failed for Recipe {RecipeCode}: {Error}", 
                        request.Code, integrationResult.ErrorMessage);
                    
                    return Result<Guid>.Error($"Failed to integrate recipe with machine: {integrationResult.ErrorMessage}");
                }

                _logger.LogInformation("✅ Machine integration completed successfully for Recipe {RecipeCode}", request.Code);
            }
            else
            {
                // If Machine integration is disabled, save directly to NexusCore database
                _repository.Add(recipe);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                
                _logger.LogInformation("💾 Recipe {RecipeCode} saved to NexusCore database (Machine integration disabled)", request.Code);
            }

            _logger.LogInformation("✅ Successfully created Recipe {RecipeCode} with ID {RecipeId}", request.Code, recipe.Id);
            
            // Return the new recipe's ID
            return Result<Guid>.Success(recipe.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to create Recipe {RecipeCode}", request.Code);
            return Result<Guid>.Error($"Failed to create recipe: {ex.Message}");
        }
    }
}
