using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when a recipe is activated.
/// </summary>
public sealed class RecipeActivatedEvent : DomainEvent
{
    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The recipe name.
    /// </summary>
    public string RecipeName { get; }

    /// <summary>
    /// The current version.
    /// </summary>
    public int Version { get; }

    /// <summary>
    /// Whether the recipe is approved.
    /// </summary>
    public bool IsApproved { get; }

    /// <summary>
    /// Who activated the recipe.
    /// </summary>
    public string? ActivatedBy { get; set; }

    /// <summary>
    /// Reason for activation.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeActivatedEvent"/> class.
    /// </summary>
    public RecipeActivatedEvent(
        Guid recipeId,
        string recipeCode,
        string recipeName,
        int version,
        bool isApproved,
        string? reason = null)
        : base(recipeId, "Recipe")
    {
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RecipeName = recipeName ?? throw new ArgumentNullException(nameof(recipeName));
        Version = version;
        IsApproved = isApproved;
        Reason = reason;
        
        AddMetadata("Version", version);
        AddMetadata("Approved", isApproved);
    }
}

