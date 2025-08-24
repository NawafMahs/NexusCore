using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands;

/// <summary>
/// Command to create a new recipe with Machine integration.
/// </summary>
public class CreateRecipeCommand : IRequest<Result<Guid>>
{
    /// <summary>
    /// Gets or sets the recipe name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the unique recipe code.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the recipe description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the target machine ID for the first step.
    /// </summary>
    public Guid TargetMachineId { get; set; }

    /// <summary>
    /// Gets or sets who is creating the recipe.
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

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
    /// Gets or sets whether to enable Machine integration.
    /// If true, the recipe will be synchronized with the target machine via RabbitMQ.
    /// </summary>
    public bool EnableMachineIntegration { get; set; } = true;

    /// <summary>
    /// Gets or sets the initial recipe steps.
    /// </summary>
    public List<CreateRecipeStepDto> Steps { get; set; } = new();
}

/// <summary>
/// DTO for creating recipe steps.
/// </summary>
public class CreateRecipeStepDto
{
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
    /// Gets or sets the machine ID for this step (optional, defaults to recipe's target machine for step 1).
    /// </summary>
    public Guid? MachineId { get; set; }
}
