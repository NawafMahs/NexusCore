using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when a step is added to a recipe.
/// </summary>
public sealed class RecipeStepAddedEvent : DomainEvent
{
    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The step number.
    /// </summary>
    public int StepNumber { get; }

    /// <summary>
    /// The step description.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// The duration in minutes.
    /// </summary>
    public int DurationMinutes { get; }

    /// <summary>
    /// The target temperature for this step (if any).
    /// </summary>
    public decimal? TargetTemperature { get; }

    /// <summary>
    /// The total number of steps after addition.
    /// </summary>
    public int TotalSteps { get; }

    /// <summary>
    /// The new estimated cycle time in minutes.
    /// </summary>
    public int NewEstimatedCycleTime { get; }

    /// <summary>
    /// Who added the step.
    /// </summary>
    public string? AddedBy { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeStepAddedEvent"/> class.
    /// </summary>
    public RecipeStepAddedEvent(
        Guid recipeId,
        string recipeCode,
        int stepNumber,
        string description,
        int durationMinutes,
        decimal? targetTemperature,
        int totalSteps,
        int newEstimatedCycleTime)
        : base(recipeId, "Recipe")
    {
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        StepNumber = stepNumber;
        Description = description ?? throw new ArgumentNullException(nameof(description));
        DurationMinutes = durationMinutes;
        TargetTemperature = targetTemperature;
        TotalSteps = totalSteps;
        NewEstimatedCycleTime = newEstimatedCycleTime;
        
        AddMetadata("StepNumber", stepNumber);
        AddMetadata("TotalSteps", totalSteps);
        
        if (targetTemperature.HasValue)
        {
            AddMetadata("TargetTemp", targetTemperature.Value);
        }
    }
}

