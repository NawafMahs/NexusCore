using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Common;
using NexusCore.Core.Repositories;
using NexusCore.Utilities;

using NexusCore.Domain.Recipes.Entities;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Queries.GetRecipes;

/// <summary>
/// Handler for getting recipes with filtering and pagination.
/// </summary>
//public sealed class GetRecipesQueryHandler : IQueryHandler<GetRecipesQuery, PagedResult<RecipeDto>>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly ILogger<GetRecipesQueryHandler> _logger;

//    /// <summary>
//    /// Initializes a new instance of the <see cref="GetRecipesQueryHandler"/> class.
//    /// </summary>
//    /// <param name="unitOfWork">The unit of work.</param>
//    /// <param name="logger">The logger.</param>
//    public GetRecipesQueryHandler(
//        IUnitOfWork unitOfWork,
//        ILogger<GetRecipesQueryHandler> logger)
//    {
//        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
//        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//    }

//    /// <inheritdoc />
//    public async Task<Result<PagedResult<RecipeDto>>> Handle(GetRecipesQuery request, CancellationToken cancellationToken)
//    {
//        try
//        {
//            // Build the predicate based on filters
//            var predicate = BuildPredicate(request);

//            // Get paginated results
//            var pagedRecipes = await _unitOfWork.Recipes.GetPagedAsync(
//                predicate,
//                request.PageNumber,
//                request.PageSize,
//                cancellationToken);

//            // Map to DTOs
//            var recipeDtos = pagedRecipes.Items.Select(MapToDto);

//            var result = PagedResult<RecipeDto>.Create(
//                recipeDtos,
//                pagedRecipes.PageNumber,
//                pagedRecipes.PageSize,
//                pagedRecipes.TotalCount);

//            _logger.LogInformation(LogMessages.RecipeManagement.RecipeRetrieved, result.Items.Count());

//            return Result.Success(result);
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, LogMessages.RecipeManagement.RecipeRetrievalFailed);
//            return Result<PagedResult<RecipeDto>>.Conflict(
//               "An error occurred while retrieving recipes.");
//        }
//    }

//    /// <summary>
//    /// Builds the predicate for filtering recipes.
//    /// </summary>
//    /// <param name="request">The query request.</param>
//    /// <returns>The predicate expression.</returns>
//    private static System.Linq.Expressions.Expression<Func<Recipe, bool>> BuildPredicate(GetRecipesQuery request)
//    {
//        return recipe =>
//            (request.IncludeInactive || recipe.IsActive) &&
//            (request.OnlyApproved == false || recipe.IsApproved) &&
//            (string.IsNullOrEmpty(request.SearchTerm) ||
//             recipe.Name.Contains(request.SearchTerm) ||
//             recipe.Code.Contains(request.SearchTerm)) &&
//            (request.MachineId == null || recipe.Machines.Any(m => m.Id == request.MachineId));
//    }

//    /// <summary>
//    /// Maps a Recipe entity to a RecipeDto.
//    /// </summary>
//    /// <param name="recipe">The recipe entity.</param>
//    /// <returns>The recipe DTO.</returns>
//    private static RecipeDto MapToDto(Recipe recipe)
//    {
//        return new RecipeDto
//        {
//            Id = recipe.Id,
//            Name = recipe.Name,
//            Code = recipe.Code,
//            Description = recipe.Description,
//            TankTemperature = recipe.TankTemperature,
//            FountainTemperature = recipe.FountainTemperature,
//            MixerSpeed = recipe.MixerSpeed,
//            FountainEnabled = recipe.FountainEnabled,
//            MoldHeaterTemperature = recipe.MoldHeaterTemperature,
//            VibrationIntensity = recipe.VibrationIntensity,
//            VibrationHeaterTemperature = recipe.VibrationHeaterTemperature,
//            PedalEnabled = recipe.PedalEnabled,
//            PedalOnTimerSeconds = recipe.PedalOnTimerSeconds,
//            PedalPiggyRotation = recipe.PedalPiggyRotation,
//            HeatingGoal = recipe.HeatingGoal,
//            CoolingGoal = recipe.CoolingGoal,
//            PouringGoal = recipe.PouringGoal,
//            EstimatedCycleTimeMinutes = recipe.EstimatedCycleTimeMinutes,
//            Version = recipe.Version,
//            IsActive = recipe.IsActive,
//            IsApproved = recipe.IsApproved,
//            CreatedAt = recipe.CreatedAt,
//            LastModifiedAt = recipe.LastModifiedAt,
//            ApprovedBy = recipe.ApprovedBy,
//            ApprovedAt = recipe.ApprovedAt,
//            TemperingProcessSummary = recipe.GetTemperingProcessSummary()
//        };
//    }
//}
