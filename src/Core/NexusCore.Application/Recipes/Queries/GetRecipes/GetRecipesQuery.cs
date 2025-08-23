using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Queries.GetRecipes;

/// <summary>
/// Query to get recipes with optional filtering and pagination.
/// </summary>
public sealed class GetRecipesQuery : IRequest<Result<PaginatedList<object>>>
{
    /// <summary>
    /// Gets or sets the page number.
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Gets or sets the search term.
    /// </summary>
    public string? SearchTerm { get; set; }
}
//    /// <summary>
//    /// Gets the page number (1-based).
//    /// </summary>
//    public int PageNumber { get; init; } = 1;

//    /// <summary>
//    /// Gets the page size.
//    /// </summary>
//    public int PageSize { get; init; } = 20;

//    /// <summary>
//    /// Gets whether to include inactive recipes.
//    /// </summary>
//    public bool IncludeInactive { get; init; } = false;

//    /// <summary>
//    /// Gets the search term for filtering by name or code.
//    /// </summary>
//    public string? SearchTerm { get; init; }

//    /// <summary>
//    /// Gets whether to include only approved recipes.
//    /// </summary>
//    public bool OnlyApproved { get; init; } = false;

//    /// <summary>
//    /// Gets the machine ID to filter recipes by compatibility.
//    /// </summary>
//    public Guid? MachineId { get; init; }
//}

///// <summary>
///// Data transfer object for recipe information.
///// </summary>
//public sealed record RecipeDto
//{
//    /// <summary>
//    /// Gets the recipe ID.
//    /// </summary>
//    public Guid Id { get; init; }

//    /// <summary>
//    /// Gets the recipe name.
//    /// </summary>
//    public string Name { get; init; } = string.Empty;

//    /// <summary>
//    /// Gets the recipe code.
//    /// </summary>
//    public string Code { get; init; } = string.Empty;

//    /// <summary>
//    /// Gets the recipe description.
//    /// </summary>
//    public string? Description { get; init; }

//    /// <summary>
//    /// Gets the tank temperature in Celsius.
//    /// </summary>
//    public decimal TankTemperature { get; init; }

//    /// <summary>
//    /// Gets the fountain temperature in Celsius.
//    /// </summary>
//    public decimal FountainTemperature { get; init; }

//    /// <summary>
//    /// Gets the mixer speed (0-100%).
//    /// </summary>
//    public decimal MixerSpeed { get; init; }

//    /// <summary>
//    /// Gets whether the fountain is enabled.
//    /// </summary>
//    public bool FountainEnabled { get; init; }

//    /// <summary>
//    /// Gets the mold heater temperature in Celsius.
//    /// </summary>
//    public decimal MoldHeaterTemperature { get; init; }

//    /// <summary>
//    /// Gets the vibration intensity (0-100%).
//    /// </summary>
//    public decimal VibrationIntensity { get; init; }

//    /// <summary>
//    /// Gets the vibration heater temperature in Celsius.
//    /// </summary>
//    public decimal VibrationHeaterTemperature { get; init; }

//    /// <summary>
//    /// Gets whether the pedal is enabled.
//    /// </summary>
//    public bool PedalEnabled { get; init; }

//    /// <summary>
//    /// Gets the pedal on timer duration in seconds.
//    /// </summary>
//    public int PedalOnTimerSeconds { get; init; }

//    /// <summary>
//    /// Gets the pedal piggyback rotation setting.
//    /// </summary>
//    public decimal PedalPiggyRotation { get; init; }

//    /// <summary>
//    /// Gets the heating goal temperature in Celsius.
//    /// </summary>
//    public decimal HeatingGoal { get; init; }

//    /// <summary>
//    /// Gets the cooling goal temperature in Celsius.
//    /// </summary>
//    public decimal CoolingGoal { get; init; }

//    /// <summary>
//    /// Gets the pouring goal temperature in Celsius.
//    /// </summary>
//    public decimal PouringGoal { get; init; }

//    /// <summary>
//    /// Gets the estimated cycle time in minutes.
//    /// </summary>
//    public int EstimatedCycleTimeMinutes { get; init; }

//    /// <summary>
//    /// Gets the recipe version number.
//    /// </summary>
//    public int Version { get; init; }

//    /// <summary>
//    /// Gets whether this recipe is active.
//    /// </summary>
//    public bool IsActive { get; init; }

//    /// <summary>
//    /// Gets whether this recipe is approved for production.
//    /// </summary>
//    public bool IsApproved { get; init; }

//    /// <summary>
//    /// Gets when this recipe was created.
//    /// </summary>
//    public DateTime CreatedAt { get; init; }

//    /// <summary>
//    /// Gets when this recipe was last modified.
//    /// </summary>
//    public DateTime? LastModifiedAt { get; init; }

//    /// <summary>
//    /// Gets who approved this recipe.
//    /// </summary>
//    public string? ApprovedBy { get; init; }

//    /// <summary>
//    /// Gets when this recipe was approved.
//    /// </summary>
//    public DateTime? ApprovedAt { get; init; }

//    /// <summary>
//    /// Gets the tempering process summary.
//    /// </summary>
//    public string TemperingProcessSummary { get; init; } = string.Empty;
//}
