using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Machines.Entities;

namespace NexusCore.Domain.Recipes.Entities;

/// <summary>
/// Represents the execution of a recipe on a machine.
/// </summary>
public class RecipeExecution : BaseEntity
{
    /// <summary>
    /// Gets or sets the reference to the machine.
    /// </summary>
    public Guid MachineRef { get; set; }

    /// <summary>
    /// Gets or sets the reference to the recipe.
    /// </summary>
    public Guid RecipeRef { get; set; }

    /// <summary>
    /// Gets or sets the machine.
    /// </summary>
    public Machine Machine { get; set; } = default!;

    /// <summary>
    /// Gets or sets the recipe.
    /// </summary>
    public Recipe Recipe { get; set; } = default!;

    /// <summary>
    /// Gets or sets when the execution started.
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Gets or sets when the execution ended.
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// Protected constructor for ORM.
    /// </summary>
    protected RecipeExecution() { }

    /// <summary>
    /// Creates a new recipe execution.
    /// </summary>
    /// <param name="machine">The machine.</param>
    /// <param name="recipe">The recipe.</param>
    public RecipeExecution(Machine machine, Recipe recipe)
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;
        
        Recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));
        RecipeRef = recipe.Id;
        
        StartTime = DateTime.UtcNow;
        EndTime = StartTime.AddMinutes(recipe.EstimatedCycleTimeMinutes);
    }

    /// <summary>
    /// Completes the execution.
    /// </summary>
    public void Complete()
    {
        EndTime = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets the duration of the execution.
    /// </summary>
    /// <returns>The duration as a TimeSpan.</returns>
    public TimeSpan GetDuration()
    {
        return EndTime - StartTime;
    }
}