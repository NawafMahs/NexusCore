using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands;

/// <summary>
/// Command to update an existing recipe.
/// </summary>
public class UpdateRecipeCommand : IRequest<Result<Guid>>
{
    /// <summary>
    /// Gets or sets the recipe ID to update.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the recipe name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the recipe description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the heating temperature goal.
    /// </summary>
    public decimal? HeatingGoal { get; set; }

    /// <summary>
    /// Gets or sets the cooling temperature goal.
    /// </summary>
    public decimal? CoolingGoal { get; set; }

    /// <summary>
    /// Gets or sets the pouring temperature goal.
    /// </summary>
    public decimal? PouringGoal { get; set; }

    /// <summary>
    /// Gets or sets the mixer speed percentage.
    /// </summary>
    public decimal? MixerSpeed { get; set; }

    /// <summary>
    /// Gets or sets the vibration intensity percentage.
    /// </summary>
    public decimal? VibrationIntensity { get; set; }

    /// <summary>
    /// Gets or sets the temperature tolerance.
    /// </summary>
    public decimal? TemperatureTolerance { get; set; }

    /// <summary>
    /// Gets or sets the target machine ID.
    /// </summary>
    public Guid? TargetMachineId { get; set; }

    /// <summary>
    /// Gets or sets who is updating the recipe.
    /// </summary>
    public string UpdatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether to synchronize changes with the machine.
    /// </summary>
    public bool SynchronizeWithMachine { get; set; } = true;
}

/// <summary>
/// Command to delete (deactivate) a recipe.
/// </summary>
public class DeleteRecipeCommand : IRequest<Result<bool>>
{
    /// <summary>
    /// Gets or sets the recipe ID to delete.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets who is deleting the recipe.
    /// </summary>
    public string DeletedBy { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the reason for deletion.
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// Gets or sets whether to remove the recipe from the machine as well.
    /// </summary>
    public bool RemoveFromMachine { get; set; } = true;
}

/// <summary>
/// Command to approve a recipe.
/// </summary>
public class ApproveRecipeCommand : IRequest<Result<bool>>
{
    /// <summary>
    /// Gets or sets the recipe ID to approve.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets who is approving the recipe.
    /// </summary>
    public string ApprovedBy { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets approval comments.
    /// </summary>
    public string? Comments { get; set; }
}

/// <summary>
/// Command to revoke recipe approval.
/// </summary>
public class RevokeRecipeApprovalCommand : IRequest<Result<bool>>
{
    /// <summary>
    /// Gets or sets the recipe ID to revoke approval for.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets who is revoking the approval.
    /// </summary>
    public string RevokedBy { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the reason for revoking approval.
    /// </summary>
    public string? Reason { get; set; }
}

/// <summary>
/// Command to add a step to a recipe.
/// </summary>
public class AddRecipeStepCommand : IRequest<Result<bool>>
{
    /// <summary>
    /// Gets or sets the recipe ID.
    /// </summary>
    public Guid RecipeId { get; set; }

    /// <summary>
    /// Gets or sets the step number.
    /// </summary>
    public int StepNumber { get; set; }

    /// <summary>
    /// Gets or sets the step description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the step duration in minutes.
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Gets or sets the target temperature for this step.
    /// </summary>
    public decimal? TargetTemperature { get; set; }

    /// <summary>
    /// Gets or sets the machine ID for this step.
    /// </summary>
    public Guid? MachineId { get; set; }

    /// <summary>
    /// Gets or sets who is adding the step.
    /// </summary>
    public string AddedBy { get; set; } = string.Empty;
}

/// <summary>
/// Command to remove a step from a recipe.
/// </summary>
public class RemoveRecipeStepCommand : IRequest<Result<bool>>
{
    /// <summary>
    /// Gets or sets the recipe ID.
    /// </summary>
    public Guid RecipeId { get; set; }

    /// <summary>
    /// Gets or sets the step number to remove.
    /// </summary>
    public int StepNumber { get; set; }

    /// <summary>
    /// Gets or sets who is removing the step.
    /// </summary>
    public string RemovedBy { get; set; } = string.Empty;
}
