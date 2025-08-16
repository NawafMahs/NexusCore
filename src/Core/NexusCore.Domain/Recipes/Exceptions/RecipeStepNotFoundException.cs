using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Exceptions;

/// <summary>
/// Exception thrown when a recipe step is not found.
/// </summary>
public sealed class RecipeStepNotFoundException : DomainException
{
    /// <summary>
    /// The recipe ID.
    /// </summary>
    public Guid RecipeId { get; }

    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The step number that was not found.
    /// </summary>
    public int StepNumber { get; }

    /// <summary>
    /// The total number of steps in the recipe.
    /// </summary>
    public int TotalSteps { get; }

    /// <summary>
    /// The attempted operation.
    /// </summary>
    public string AttemptedOperation { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeStepNotFoundException"/> class.
    /// </summary>
    public RecipeStepNotFoundException(
        Guid recipeId,
        string recipeCode,
        int stepNumber,
        int totalSteps,
        string attemptedOperation)
        : base(
            $"Step {stepNumber} not found in recipe '{recipeCode}'. " +
            $"Recipe has {totalSteps} step(s).",
            "RECIPE_STEP_NOT_FOUND")
    {
        RecipeId = recipeId;
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        StepNumber = stepNumber;
        TotalSteps = totalSteps;
        AttemptedOperation = attemptedOperation ?? throw new ArgumentNullException(nameof(attemptedOperation));
        
        WithDetail("RecipeId", recipeId)
            .WithDetail("RecipeCode", recipeCode)
            .WithDetail("StepNumber", stepNumber)
            .WithDetail("TotalSteps", totalSteps)
            .WithDetail("Operation", attemptedOperation);
    }
}

