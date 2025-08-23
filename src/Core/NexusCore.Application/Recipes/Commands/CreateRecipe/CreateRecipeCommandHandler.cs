using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Common;
using NexusCore.Utilities;

using NexusCore.Domain.Recipes.Entities;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands.CreateRecipe;

/// <summary>
/// Handler for creating a new recipe.
/// </summary>
//public sealed class CreateRecipeCommandHandler : ICommandHandler<CreateRecipeCommand, Result<Guid>>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly ILogger<CreateRecipeCommandHandler> _logger;

//    /// <summary>
//    /// Initializes a new instance of the <see cref="CreateRecipeCommandHandler"/> class.
//    /// </summary>
//    /// <param name="unitOfWork">The unit of work.</param>
//    /// <param name="logger">The logger.</param>
//    public CreateRecipeCommandHandler(
//        IUnitOfWork unitOfWork,
//        ILogger<CreateRecipeCommandHandler> logger)
//    {
//        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
//        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//    }

//    /// <inheritdoc />
//    public async Task<Result<Guid>> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
//    {
//        try
//        {
//            // Check if recipe code already exists
//            var existingRecipe = await _unitOfWork.Recipes.FirstOrDefaultAsync(
//                r => r.Code == request.Code,
//                cancellationToken);

//            if (existingRecipe != null)
//            {
//                return Result.Conflict($"Recipe with code '{request.Code}' already exists.");
//            }

//            // Create new recipe
//            var recipe = new Recipe(
//                request.Name,
//                request.Code,
//                request.TankTemperature,
//                request.FountainTemperature,
//                request.MixerSpeed,
//                request.FountainEnabled,
//                request.MoldHeaterTemperature,
//                request.VibrationIntensity,
//                request.VibrationHeaterTemperature,
//                request.PedalEnabled,
//                request.PedalOnTimerSeconds,
//                request.PedalPiggyRotation,
//                request.HeatingGoal,
//                request.CoolingGoal,
//                request.PouringGoal);

//            // Set optional properties
//            if (!string.IsNullOrEmpty(request.Description))
//            {
//                recipe.SetDescription(request.Description);
//            }

//            if (request.EstimatedCycleTimeMinutes > 0)
//            {
//                recipe.SetEstimatedCycleTime(request.EstimatedCycleTimeMinutes);
//            }

//            // Add to repository
//            await _unitOfWork.Recipes.AddAsync(recipe, cancellationToken);

//            // Save changes
//            await _unitOfWork.SaveChangesAsync(cancellationToken);

//            _logger.LogInformation(LogMessages.RecipeManagement.RecipeCreated, recipe.Id, recipe.Name, recipe.Code);

//            return Result.Success(recipe.Id);
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, LogMessages.RecipeManagement.RecipeCreationFailed, request.Code);
//            return Result.Conflict("An error occurred while creating the recipe.");
//        }
//    }
//}
