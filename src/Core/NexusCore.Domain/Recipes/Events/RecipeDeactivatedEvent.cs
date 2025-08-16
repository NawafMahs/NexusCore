using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when a recipe is deactivated.
/// </summary>
public sealed class RecipeDeactivatedEvent : DomainEvent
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
    /// The reason for deactivation.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// Whether approval was also revoked.
    /// </summary>
    public bool ApprovalRevoked { get; }

    /// <summary>
    /// Who deactivated the recipe.
    /// </summary>
    public string DeactivatedBy { get; }

    /// <summary>
    /// Whether there are active productions using this recipe.
    /// </summary>
    public bool HasActiveProductions { get; }

    /// <summary>
    /// Replacement recipe code (if any).
    /// </summary>
    public string? ReplacementRecipeCode { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeDeactivatedEvent"/> class.
    /// </summary>
    public RecipeDeactivatedEvent(
        Guid recipeId,
        string recipeCode,
        string recipeName,
        string reason,
        string deactivatedBy,
        bool approvalRevoked = true,
        bool hasActiveProductions = false,
        string? replacementRecipeCode = null)
        : base(recipeId, "Recipe")
    {
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RecipeName = recipeName ?? throw new ArgumentNullException(nameof(recipeName));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
        DeactivatedBy = deactivatedBy ?? throw new ArgumentNullException(nameof(deactivatedBy));
        ApprovalRevoked = approvalRevoked;
        HasActiveProductions = hasActiveProductions;
        ReplacementRecipeCode = replacementRecipeCode;
        
        SetTriggeredBy(deactivatedBy);
        AddMetadata("Reason", reason);
        
        if (!string.IsNullOrEmpty(replacementRecipeCode))
        {
            AddMetadata("ReplacedBy", replacementRecipeCode);
        }
    }
}

