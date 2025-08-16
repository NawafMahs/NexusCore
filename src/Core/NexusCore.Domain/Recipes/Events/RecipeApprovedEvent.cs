using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when a recipe is approved for production use.
/// </summary>
public sealed class RecipeApprovedEvent : DomainEvent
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
    /// Who approved the recipe.
    /// </summary>
    public string ApprovedBy { get; }

    /// <summary>
    /// The version that was approved.
    /// </summary>
    public int ApprovedVersion { get; }

    /// <summary>
    /// The number of steps in the approved recipe.
    /// </summary>
    public int StepCount { get; }

    /// <summary>
    /// The estimated cycle time in minutes.
    /// </summary>
    public int EstimatedCycleTimeMinutes { get; }

    /// <summary>
    /// Comments or notes about the approval.
    /// </summary>
    public string? ApprovalComments { get; }

    /// <summary>
    /// Test batch results (if any).
    /// </summary>
    public TestBatchResult? TestBatch { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeApprovedEvent"/> class.
    /// </summary>
    public RecipeApprovedEvent(
        Guid recipeId,
        string recipeCode,
        string recipeName,
        string approvedBy,
        int approvedVersion,
        int stepCount,
        int estimatedCycleTimeMinutes,
        string? approvalComments = null)
        : base(recipeId, "Recipe")
    {
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RecipeName = recipeName ?? throw new ArgumentNullException(nameof(recipeName));
        ApprovedBy = approvedBy ?? throw new ArgumentNullException(nameof(approvedBy));
        ApprovedVersion = approvedVersion;
        StepCount = stepCount;
        EstimatedCycleTimeMinutes = estimatedCycleTimeMinutes;
        ApprovalComments = approvalComments;
        
        SetTriggeredBy(approvedBy);
        AddMetadata("Version", approvedVersion);
        AddMetadata("StepCount", stepCount);
    }

    /// <summary>
    /// Represents test batch results for recipe approval.
    /// </summary>
    public class TestBatchResult
    {
        public string BatchNumber { get; set; } = string.Empty;
        public DateTime TestDate { get; set; }
        public bool Passed { get; set; }
        public decimal? QualityScore { get; set; }
        public string? Notes { get; set; }
    }
}

