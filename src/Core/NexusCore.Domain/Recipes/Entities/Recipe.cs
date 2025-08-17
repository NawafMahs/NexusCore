using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Common;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Recipes.Events;

namespace NexusCore.Domain.Recipes.Entities;

/// <summary>
/// Represents a recipe for production with temperature parameters and version control.
/// Aggregate root for the Recipe aggregate.
/// </summary>
public class Recipe : AggregateRoot
{
    private readonly List<MachineOperationLog> _operationLogs = new();
    private readonly List<RecipeStep> _steps = new();

    /// <summary>
    /// Gets the machines that can use this recipe.
    /// </summary>
    public ICollection<Machine> Machines { get; private set; } = new List<Machine>();

    /// <summary>
    /// Gets the recipe name.
    /// </summary>
    public string Name { get; private set; } = default!;

    /// <summary>
    /// Gets the unique recipe code.
    /// </summary>
    public string Code { get; private set; } = default!;

    /// <summary>
    /// Gets the recipe description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the heating temperature in Celsius.
    /// </summary>
    public decimal HeatingTemperature { get; private set; }

    /// <summary>
    /// Gets the cooling temperature in Celsius.
    /// </summary>
    public decimal CoolingTemperature { get; private set; }

    /// <summary>
    /// Gets the pouring temperature in Celsius.
    /// </summary>
    public decimal PouringTemperature { get; private set; }

    /// <summary>
    /// Gets the tolerance for temperature variations (±).
    /// </summary>
    public decimal TemperatureTolerance { get; private set; }

    /// <summary>
    /// Gets the estimated cycle time in minutes.
    /// </summary>
    public int EstimatedCycleTimeMinutes { get; private set; }

    /// <summary>
    /// Gets the recipe version number.
    /// </summary>
    public int Version { get; private set; }

    /// <summary>
    /// Gets whether this recipe is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets whether this recipe is approved for production.
    /// </summary>
    public bool IsApproved { get; private set; }

    /// <summary>
    /// Gets when this recipe was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets when this recipe was last modified.
    /// </summary>
    public DateTime? LastModifiedAt { get; private set; }

    /// <summary>
    /// Gets who approved this recipe.
    /// </summary>
    public string? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets when this recipe was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the operation logs associated with this recipe.
    /// </summary>
    public IReadOnlyCollection<MachineOperationLog> OperationLogs => _operationLogs.AsReadOnly();

    /// <summary>
    /// Gets the recipe steps.
    /// </summary>
    public IReadOnlyCollection<RecipeStep> Steps => _steps.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="Recipe"/> class.
    /// </summary>
    /// <param name="name">The recipe name.</param>
    /// <param name="code">The unique recipe code.</param>
    /// <param name="heatingTemp">Heating temperature in Celsius.</param>
    /// <param name="coolingTemp">Cooling temperature in Celsius.</param>
    /// <param name="pouringTemp">Pouring temperature in Celsius.</param>
    public Recipe(
        string name, 
        string code, 
        decimal heatingTemp, 
        decimal coolingTemp, 
        decimal pouringTemp)
    {
        SetName(name);
        SetCode(code);
        SetTemperatures(heatingTemp, coolingTemp, pouringTemp);
        
        TemperatureTolerance = 2.0m; // Default ±2°C
        EstimatedCycleTimeMinutes = 30; // Default 30 minutes
        Version = 1;
        IsActive = true;
        IsApproved = false;
        CreatedAt = DateTime.UtcNow;
        
        // Raise domain event
        var @event = new RecipeCreatedEvent(
            Id,
            Code,
            Name,
            HeatingTemperature,
            CoolingTemperature,
            PouringTemperature,
            Version,
            IsActive);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected Recipe() { }

    /// <summary>
    /// Sets the recipe name.
    /// </summary>
    /// <param name="name">The new name.</param>
    /// <exception cref="ArgumentException">Thrown when name is null or whitespace.</exception>
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Recipe name cannot be empty.", nameof(name));
            
        Name = name.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the recipe code.
    /// </summary>
    /// <param name="code">The new code.</param>
    /// <exception cref="ArgumentException">Thrown when code is null or whitespace.</exception>
    public void SetCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Recipe code cannot be empty.", nameof(code));
            
        Code = code.Trim().ToUpperInvariant();
    }

    /// <summary>
    /// Sets the recipe description.
    /// </summary>
    /// <param name="description">The description.</param>
    public void SetDescription(string? description)
    {
        Description = description?.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the temperature parameters.
    /// </summary>
    /// <param name="heatingTemp">Heating temperature.</param>
    /// <param name="coolingTemp">Cooling temperature.</param>
    /// <param name="pouringTemp">Pouring temperature.</param>
    /// <exception cref="ArgumentException">Thrown when temperatures are invalid.</exception>
    public void SetTemperatures(decimal heatingTemp, decimal coolingTemp, decimal pouringTemp)
    {
        // Validate temperature logic
        if (heatingTemp < 0 || heatingTemp > 200)
            throw new ArgumentException("Heating temperature must be between 0°C and 200°C.", nameof(heatingTemp));
            
        if (coolingTemp < -50 || coolingTemp > 100)
            throw new ArgumentException("Cooling temperature must be between -50°C and 100°C.", nameof(coolingTemp));
            
        if (pouringTemp < coolingTemp || pouringTemp > heatingTemp)
            throw new ArgumentException("Pouring temperature must be between cooling and heating temperatures.", nameof(pouringTemp));
            
        HeatingTemperature = heatingTemp;
        CoolingTemperature = coolingTemp;
        PouringTemperature = pouringTemp;
        LastModifiedAt = DateTime.UtcNow;
        
        // Increment version when temperatures change
        if (IsApproved)
        {
            Version++;
            IsApproved = false; // Needs re-approval after changes
            ApprovedBy = null;
            ApprovedAt = null;
        }
    }

    /// <summary>
    /// Sets the temperature tolerance.
    /// </summary>
    /// <param name="tolerance">The tolerance value (±).</param>
    /// <exception cref="ArgumentException">Thrown when tolerance is invalid.</exception>
    public void SetTemperatureTolerance(decimal tolerance)
    {
        if (tolerance <= 0 || tolerance > 10)
            throw new ArgumentException("Temperature tolerance must be between 0°C and 10°C.", nameof(tolerance));
            
        TemperatureTolerance = tolerance;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the estimated cycle time.
    /// </summary>
    /// <param name="minutes">The cycle time in minutes.</param>
    /// <exception cref="ArgumentException">Thrown when minutes is invalid.</exception>
    public void SetEstimatedCycleTime(int minutes)
    {
        if (minutes <= 0 || minutes > 480) // Max 8 hours
            throw new ArgumentException("Cycle time must be between 1 and 480 minutes.", nameof(minutes));
            
        EstimatedCycleTimeMinutes = minutes;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds a step to the recipe.
    /// </summary>
    /// <param name="stepNumber">The step number.</param>
    /// <param name="description">The step description.</param>
    /// <param name="durationMinutes">The step duration.</param>
    /// <param name="targetTemperature">The target temperature for this step.</param>
    public void AddStep(int stepNumber, string description, int durationMinutes, decimal? targetTemperature = null)
    {
        if (_steps.Any(s => s.StepNumber == stepNumber))
            throw new InvalidOperationException($"Step {stepNumber} already exists.");
            
        var step = new RecipeStep(this, stepNumber, description, durationMinutes, targetTemperature);
        _steps.Add(step);
        LastModifiedAt = DateTime.UtcNow;
        
        // Recalculate total cycle time
        EstimatedCycleTimeMinutes = _steps.Sum(s => s.DurationMinutes);
    }

    /// <summary>
    /// Removes a step from the recipe.
    /// </summary>
    /// <param name="stepNumber">The step number to remove.</param>
    public void RemoveStep(int stepNumber)
    {
        var step = _steps.FirstOrDefault(s => s.StepNumber == stepNumber);
        if (step != null)
        {
            _steps.Remove(step);
            LastModifiedAt = DateTime.UtcNow;
            
            // Reorder remaining steps
            var remainingSteps = _steps.OrderBy(s => s.StepNumber).ToList();
            for (int i = 0; i < remainingSteps.Count; i++)
            {
                remainingSteps[i].UpdateStepNumber(i + 1);
            }
            
            // Recalculate total cycle time
            EstimatedCycleTimeMinutes = _steps.Sum(s => s.DurationMinutes);
        }
    }

    /// <summary>
    /// Approves the recipe for production use.
    /// </summary>
    /// <param name="approvedBy">Who is approving.</param>
    /// <exception cref="InvalidOperationException">Thrown when recipe is not active.</exception>
    public void Approve(string approvedBy)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot approve an inactive recipe.");
            
        if (string.IsNullOrWhiteSpace(approvedBy))
            throw new ArgumentException("Approved by cannot be empty.", nameof(approvedBy));
            
        IsApproved = true;
        ApprovedBy = approvedBy.Trim();
        ApprovedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Revokes the recipe approval.
    /// </summary>
    public void RevokeApproval()
    {
        IsApproved = false;
        ApprovedBy = null;
        ApprovedAt = null;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates the recipe.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates the recipe.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        IsApproved = false; // Deactivated recipes cannot be approved
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a copy of this recipe with a new code.
    /// </summary>
    /// <param name="newCode">The code for the new recipe.</param>
    /// <param name="newName">The name for the new recipe.</param>
    /// <returns>A new recipe instance.</returns>
    public Recipe Clone(string newCode, string newName)
    {
        var clone = new Recipe(newName, newCode, HeatingTemperature, CoolingTemperature, PouringTemperature)
        {
            Description = Description,
            TemperatureTolerance = TemperatureTolerance,
            EstimatedCycleTimeMinutes = EstimatedCycleTimeMinutes,
            IsActive = false, // Cloned recipes start as inactive
            IsApproved = false // Cloned recipes need approval
        };
        
        // Copy steps
        foreach (var step in _steps.OrderBy(s => s.StepNumber))
        {
            clone.AddStep(step.StepNumber, step.Description, step.DurationMinutes, step.TargetTemperature);
        }
        
        return clone;
    }

    /// <summary>
    /// Validates if a temperature reading is within tolerance.
    /// </summary>
    /// <param name="actualTemp">The actual temperature.</param>
    /// <param name="targetTemp">The target temperature.</param>
    /// <returns>True if within tolerance.</returns>
    public bool IsTemperatureWithinTolerance(decimal actualTemp, decimal targetTemp)
    {
        return Math.Abs(actualTemp - targetTemp) <= TemperatureTolerance;
    }

    /// <summary>
    /// Checks if the recipe can be used for production.
    /// </summary>
    public bool CanBeUsedForProduction()
    {
        return IsActive && IsApproved && _steps.Any();
    }

    /// <summary>
    /// Adds a machine that can use this recipe.
    /// </summary>
    /// <param name="machine">The machine to add.</param>
    public void AddMachine(Machine machine)
    {
        if (machine == null) throw new ArgumentNullException(nameof(machine));
        
        if (!((List<Machine>)Machines).Contains(machine))
        {
            ((List<Machine>)Machines).Add(machine);
            machine.AddRecipe(this);
        }
    }

    /// <summary>
    /// Removes a machine from using this recipe.
    /// </summary>
    /// <param name="machine">The machine to remove.</param>
    public void RemoveMachine(Machine machine)
    {
        if (machine == null) throw new ArgumentNullException(nameof(machine));
        
        if (((List<Machine>)Machines).Contains(machine))
        {
            ((List<Machine>)Machines).Remove(machine);
        }
    }
}

/// <summary>
/// Represents a step in a recipe.
/// </summary>
public class RecipeStep : BaseEntity
{
    /// <summary>
    /// Gets the recipe this step belongs to.
    /// </summary>
    public Recipe Recipe { get; private set; } = default!;

    /// <summary>
    /// Gets the recipe reference.
    /// </summary>
    public Guid RecipeRef { get; private set; }

    /// <summary>
    /// Gets the step number (order).
    /// </summary>
    public int StepNumber { get; private set; }

    /// <summary>
    /// Gets the step description.
    /// </summary>
    public string Description { get; private set; } = default!;

    /// <summary>
    /// Gets the duration in minutes.
    /// </summary>
    public int DurationMinutes { get; private set; }

    /// <summary>
    /// Gets the target temperature for this step (optional).
    /// </summary>
    public decimal? TargetTemperature { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeStep"/> class.
    /// </summary>
    internal RecipeStep(Recipe recipe, int stepNumber, string description, int durationMinutes, decimal? targetTemperature)
    {
        Recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));
        RecipeRef = recipe.Id;
        StepNumber = stepNumber;
        
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Step description cannot be empty.", nameof(description));
            
        Description = description.Trim();
        
        if (durationMinutes <= 0)
            throw new ArgumentException("Duration must be greater than 0 minutes.", nameof(durationMinutes));
            
        DurationMinutes = durationMinutes;
        TargetTemperature = targetTemperature;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected RecipeStep() { }

    /// <summary>
    /// Updates the step number (used for reordering).
    /// </summary>
    internal void UpdateStepNumber(int newStepNumber)
    {
        StepNumber = newStepNumber;
    }
}