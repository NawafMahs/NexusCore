using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Exceptions;

/// <summary>
/// Exception thrown when attempting to add a duplicate step number to a recipe.
/// </summary>
public sealed class DuplicateRecipeStepException : DomainException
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
    /// The duplicate step number.
    /// </summary>
    public int StepNumber { get; }

    /// <summary>
    /// The description of the existing step.
    /// </summary>
    public string ExistingStepDescription { get; }

    /// <summary>
    /// The description of the new step being added.
    /// </summary>
    public string NewStepDescription { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DuplicateRecipeStepException"/> class.
    /// </summary>
    public DuplicateRecipeStepException(
        Guid recipeId,
        string recipeCode,
        int stepNumber,
        string existingStepDescription,
        string newStepDescription)
        : base(
            $"Step {stepNumber} already exists in recipe '{recipeCode}'. " +
            $"Existing step: '{existingStepDescription}'. " +
            "Remove the existing step first or use a different step number.",
            "RECIPE_DUPLICATE_STEP")
    {
        RecipeId = recipeId;
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        StepNumber = stepNumber;
        ExistingStepDescription = existingStepDescription ?? throw new ArgumentNullException(nameof(existingStepDescription));
        NewStepDescription = newStepDescription ?? throw new ArgumentNullException(nameof(newStepDescription));
        
        WithDetail("RecipeId", recipeId)
            .WithDetail("RecipeCode", recipeCode)
            .WithDetail("StepNumber", stepNumber)
            .WithDetail("ExistingStep", existingStepDescription)
            .WithDetail("AttemptedStep", newStepDescription);
    }
}

