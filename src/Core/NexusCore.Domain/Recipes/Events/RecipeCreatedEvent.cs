using NexusCore.Domain.Common;
using NexusCore.Domain.Recipes.Entities;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when a new recipe is created.
/// </summary>
public sealed class RecipeCreatedEvent : DomainEvent
{
    /// <summary>
    /// The unique recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The recipe name.
    /// </summary>
    public string RecipeName { get; }

    /// <summary>
    /// Heating temperature in Celsius.
    /// </summary>
    public decimal HeatingTemp { get; }

    /// <summary>
    /// Cooling temperature in Celsius.
    /// </summary>
    public decimal CoolingTemp { get; }

    /// <summary>
    /// Pouring temperature in Celsius.
    /// </summary>
    public decimal PouringTemp { get; }

    /// <summary>
    /// The initial version number.
    /// </summary>
    public int Version { get; }

    /// <summary>
    /// Whether the recipe was created as active.
    /// </summary>
    public bool IsActive { get; }

    /// <summary>
    /// Who created the recipe.
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeCreatedEvent"/> class.
    /// </summary>
    public 
        RecipeCreatedEvent(
        Guid recipeId,
        string recipeCode,
        string recipeName,
        decimal heatingTemp,
        decimal coolingTemp,
        decimal pouringTemp,
        int version = 1,
        bool isActive = true)
        : base(recipeId, "Recipe")
    {
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RecipeName = recipeName ?? throw new ArgumentNullException(nameof(recipeName));
        HeatingTemp = heatingTemp;
        CoolingTemp = coolingTemp;
        PouringTemp = pouringTemp;
        Version = version;
        IsActive = isActive;
        
        AddMetadata("RecipeCode", recipeCode);
        AddMetadata("Version", version);
    }
}
