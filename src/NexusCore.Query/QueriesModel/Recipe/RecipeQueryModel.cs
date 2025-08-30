using NexusCore.Query.Abstractions;

namespace NexusCore.Query.QueriesModel.Recipe;

/// <summary>
/// Represents the recipe data returned by recipe queries.
/// </summary>
/// <param name="Id">Unique identifier of the recipe.</param>
/// <param name="Name">Recipe name.</param>
/// <param name="Code">Unique recipe code.</param>
/// <param name="Description">Recipe description.</param>
/// <param name="HeatingTemperature">Heating temperature in Celsius.</param>
/// <param name="CoolingTemperature">Cooling temperature in Celsius.</param>
/// <param name="PouringTemperature">Pouring temperature in Celsius.</param>
/// <param name="MachineRef">Machine reference this recipe is for.</param>
/// <param name="Version">Recipe version number.</param>
/// <param name="IsActive">Whether this recipe is active.</param>
/// <param name="IsApproved">Whether this recipe is approved for production.</param>
/// <param name="EstimatedCycleTimeMinutes">Estimated cycle time in minutes.</param>
/// <param name="CreatedAt">When this recipe was created.</param>
/// <param name="LastModifiedAt">When this recipe was last modified.</param>
/// <param name="ApprovedBy">Who approved this recipe.</param>
/// <param name="ApprovedAt">When this recipe was approved.</param>
public record RecipeQueryModel(
    Guid Id,
    string Name,
    string Code,
    string? Description,
    decimal HeatingTemperature,
    decimal CoolingTemperature,
    decimal PouringTemperature,
    Guid MachineRef,
    Guid? CompanyRef, // Made nullable for backward compatibility
    int Version,
    bool IsActive,
    bool IsApproved,
    int EstimatedCycleTimeMinutes,
    DateTime CreatedAt,
    DateTime? LastModifiedAt,
    string? ApprovedBy,
    DateTime? ApprovedAt
) : IQueryModel<Guid>;
