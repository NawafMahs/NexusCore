using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when a step is removed from a recipe.
/// </summary>
public sealed class RecipeStepRemovedEvent : DomainEvent
{
    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The removed step number.
    /// </summary>
    public int RemovedStepNumber { get; }

    /// <summary>
    /// The removed step description.
    /// </summary>
    public string RemovedDescription { get; }

    /// <summary>
    /// The total number of steps after removal.
    /// </summary>
    public int RemainingSteps { get; }

    /// <summary>
    /// The new estimated cycle time in minutes.
    /// </summary>
    public int NewEstimatedCycleTime { get; }

    /// <summary>
    /// Whether steps were renumbered after removal.
    /// </summary>
    public bool StepsRenumbered { get; }

    /// <summary>
    /// The reason for removal.
    /// </summary>
    public string? RemovalReason { get; }

    /// <summary>
    /// Who removed the step.
    /// </summary>
    public string? RemovedBy { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeStepRemovedEvent"/> class.
    /// </summary>
    public RecipeStepRemovedEvent(
        Guid recipeId,
        string recipeCode,
        int removedStepNumber,
        string removedDescription,
        int remainingSteps,
        int newEstimatedCycleTime,
        bool stepsRenumbered = true,
        string? removalReason = null)
        : base(recipeId, "Recipe")
    {
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RemovedStepNumber = removedStepNumber;
        RemovedDescription = removedDescription ?? throw new ArgumentNullException(nameof(removedDescription));
        RemainingSteps = remainingSteps;
        NewEstimatedCycleTime = newEstimatedCycleTime;
        StepsRenumbered = stepsRenumbered;
        RemovalReason = removalReason;
        
        AddMetadata("RemovedStep", removedStepNumber);
        AddMetadata("RemainingSteps", remainingSteps);
        
        if (stepsRenumbered)
        {
            AddMetadata("Renumbered", true);
        }
    }
}

