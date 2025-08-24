using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Common;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Recipes.Events;
using NexusCore.Domain.Recipes.Exceptions;

namespace NexusCore.Domain.Recipes.Entities;

/// <summary>
/// Represents a chocolate tempering recipe with comprehensive control parameters.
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
    /// Gets who created the recipe.
    /// </summary>
    public string CreatedBy { get; private set; } = default!;

    /// <summary>
    /// Gets the target machine ID for the first step.
    /// </summary>
    public Guid TargetMachineId { get; private set; }

    /// <summary>
    /// Gets the recipe description.
    /// </summary>
    public string? Description { get; private set; }

    // === TEMPERATURE CONTROL ===
    /// <summary>
    /// Gets the tank temperature in Celsius for chocolate melting.
    /// </summary>
    public decimal TankTemperature { get; private set; }

    /// <summary>
    /// Gets the fountain temperature in Celsius for chocolate flow.
    /// </summary>
    public decimal FountainTemperature { get; private set; }

    /// <summary>
    /// Gets the heating temperature in Celsius (legacy support).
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

    // === EQUIPMENT CONTROL ===
    /// <summary>
    /// Gets the mixer speed setting (0-100%).
    /// </summary>
    public decimal MixerSpeed { get; private set; }

    /// <summary>
    /// Gets whether the fountain is enabled.
    /// </summary>
    public bool FountainEnabled { get; private set; }

    /// <summary>
    /// Gets the mold heater temperature in Celsius.
    /// </summary>
    public decimal MoldHeaterTemperature { get; private set; }

    /// <summary>
    /// Gets the vibration intensity (0-100%).
    /// </summary>
    public decimal VibrationIntensity { get; private set; }

    /// <summary>
    /// Gets the vibration heater temperature in Celsius.
    /// </summary>
    public decimal VibrationHeaterTemperature { get; private set; }

    // === PEDAL CONTROL ===
    /// <summary>
    /// Gets whether the pedal is enabled.
    /// </summary>
    public bool PedalEnabled { get; private set; }

    /// <summary>
    /// Gets the pedal on timer duration in seconds.
    /// </summary>
    public int PedalOnTimerSeconds { get; private set; }

    /// <summary>
    /// Gets the pedal piggyback rotation setting.
    /// </summary>
    public decimal PedalPiggyRotation { get; private set; }

    // === PROCESS GOALS ===
    /// <summary>
    /// Gets the heating goal temperature in Celsius.
    /// </summary>
    public decimal HeatingGoal { get; private set; }

    /// <summary>
    /// Gets the cooling goal temperature in Celsius.
    /// </summary>
    public decimal CoolingGoal { get; private set; }

    /// <summary>
    /// Gets the pouring goal temperature in Celsius.
    /// </summary>
    public decimal PouringGoal { get; private set; }

    // === METADATA ===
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
    //public IReadOnlyCollection<MachineOperationLog> OperationLogs => _operationLogs.AsReadOnly();

    /// <summary>
    /// Gets the recipe steps.
    /// </summary>
    public IReadOnlyCollection<RecipeStep> Steps => _steps.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="Recipe"/> class with basic parameters.
    /// </summary>
    /// <param name="name">The recipe name.</param>
    /// <param name="code">The unique recipe code.</param>
    /// <param name="tankTemp">Tank temperature in Celsius.</param>
    /// <param name="fountainTemp">Fountain temperature in Celsius.</param>
    /// <param name="mixerSpeed">Mixer speed (0-100%).</param>
    /// <param name="fountainEnabled">Whether fountain is enabled.</param>
    /// <param name="moldHeaterTemp">Mold heater temperature in Celsius.</param>
    /// <param name="vibrationIntensity">Vibration intensity (0-100%).</param>
    /// <param name="vibrationHeaterTemp">Vibration heater temperature in Celsius.</param>
    /// <param name="pedalEnabled">Whether pedal is enabled.</param>
    /// <param name="pedalOnTimer">Pedal on timer in seconds.</param>
    /// <param name="pedalPiggyRotation">Pedal piggyback rotation.</param>
    /// <param name="heatingGoal">Heating goal temperature.</param>
    /// <param name="coolingGoal">Cooling goal temperature.</param>
    /// <param name="pouringGoal">Pouring goal temperature.</param>
    public Recipe(
        string name,
        string code,
        decimal tankTemp,
        decimal fountainTemp,
        decimal mixerSpeed,
        bool fountainEnabled,
        decimal moldHeaterTemp,
        decimal vibrationIntensity,
        decimal vibrationHeaterTemp,
        bool pedalEnabled,
        int pedalOnTimer,
        decimal pedalPiggyRotation,
        decimal heatingGoal,
        decimal coolingGoal,
        decimal pouringGoal)
    {
        SetName(name);
        SetCode(code);
        SetChocolateTemperingParameters(
            tankTemp, fountainTemp, mixerSpeed, fountainEnabled, moldHeaterTemp,
            vibrationIntensity, vibrationHeaterTemp, pedalEnabled, pedalOnTimer,
            pedalPiggyRotation, heatingGoal, coolingGoal, pouringGoal);

        // Set defaults
        TemperatureTolerance = 1.0m; // Default ±1°C for chocolate tempering
        EstimatedCycleTimeMinutes = 45; // Default 45 minutes for chocolate tempering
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
    /// Legacy constructor for backward compatibility.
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

        // Set default chocolate tempering values
        TankTemperature = heatingTemp;
        FountainTemperature = pouringTemp;
        MixerSpeed = 50m; // Default 50%
        FountainEnabled = true;
        MoldHeaterTemperature = 25m; // Default room temperature
        VibrationIntensity = 30m; // Default 30%
        VibrationHeaterTemperature = 25m;
        PedalEnabled = false;
        PedalOnTimerSeconds = 5;
        PedalPiggyRotation = 0m;
        HeatingGoal = heatingTemp;
        CoolingGoal = coolingTemp;
        PouringGoal = pouringTemp;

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
    /// Creates a new recipe with the specified details following the established factory pattern.
    /// </summary>
    /// <param name="name">The recipe name.</param>
    /// <param name="code">The unique recipe code.</param>
    /// <param name="description">The recipe description.</param>
    /// <param name="targetMachineId">The ID of the target machine for the first step.</param>
    /// <param name="createdBy">Who is creating the recipe.</param>
    /// <returns>A new Recipe instance.</returns>
    /// <exception cref="ArgumentException">Thrown when inputs are invalid.</exception>
    public static Recipe Create(
        string name,
        string code,
        string description,
        Guid targetMachineId,
        string createdBy)
    {
        // Validate inputs
        ValidateRecipeData(name, code, description, createdBy);

        // Trim inputs
        name = name.Trim();
        code = code.Trim().ToUpperInvariant();
        description = description?.Trim() ?? string.Empty;
        createdBy = createdBy.Trim();

        // Create the recipe with basic parameters
        var recipe = new Recipe();
        recipe.SetName(name);
        recipe.SetCode(code);
        recipe.SetDescription(description);

        // Set defaults
        recipe.TemperatureTolerance = 1.0m; // Default ±1°C for chocolate tempering
        recipe.EstimatedCycleTimeMinutes = 45; // Default 45 minutes for chocolate tempering
        recipe.Version = 1;
        recipe.IsActive = true;
        recipe.IsApproved = false;
        recipe.CreatedAt = DateTime.UtcNow;
        recipe.CreatedBy = createdBy;

        // Store target machine ID for first step validation
        recipe.TargetMachineId = targetMachineId;

        // Raise domain event
        var @event = new RecipeCreatedEvent(
            recipe.Id,
            recipe.Code,
            recipe.Name,
            0, // HeatingTemperature - will be set when parameters are configured
            0, // CoolingTemperature - will be set when parameters are configured
            0, // PouringTemperature - will be set when parameters are configured
            recipe.Version,
            recipe.IsActive);
        recipe.AddDomainEvent(@event);

        return recipe;
    }

    /// <summary>
    /// Validates recipe creation data.
    /// </summary>
    private static void ValidateRecipeData(string name, string code, string description, string createdBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Recipe name must not be empty.", nameof(name));

        if (name.Length > 100)
            throw new ArgumentException("Recipe name cannot exceed 100 characters.", nameof(name));

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Recipe code must not be empty.", nameof(code));

        if (code.Length > 20)
            throw new ArgumentException("Recipe code cannot exceed 20 characters.", nameof(code));

        if (description != null && description.Length > 500)
            throw new ArgumentException("Recipe description cannot exceed 500 characters.", nameof(description));

        if (string.IsNullOrWhiteSpace(createdBy))
            throw new ArgumentException("Created by must not be empty.", nameof(createdBy));
    }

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
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the recipe description.
    /// </summary>
    /// <param name="description">The new description.</param>
    public void SetDescription(string? description)
    {
        Description = description?.Trim() ?? string.Empty;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the target machine for the first step.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <exception cref="ArgumentException">Thrown when machine ID is empty.</exception>
    public void SetTargetMachine(Guid machineId)
    {
        if (machineId == Guid.Empty)
            throw new ArgumentException("Machine ID cannot be empty.", nameof(machineId));

        TargetMachineId = machineId;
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
    /// Sets comprehensive chocolate tempering parameters.
    /// </summary>
    /// <param name="tankTemp">Tank temperature in Celsius.</param>
    /// <param name="fountainTemp">Fountain temperature in Celsius.</param>
    /// <param name="mixerSpeed">Mixer speed (0-100%).</param>
    /// <param name="fountainEnabled">Whether fountain is enabled.</param>
    /// <param name="moldHeaterTemp">Mold heater temperature in Celsius.</param>
    /// <param name="vibrationIntensity">Vibration intensity (0-100%).</param>
    /// <param name="vibrationHeaterTemp">Vibration heater temperature in Celsius.</param>
    /// <param name="pedalEnabled">Whether pedal is enabled.</param>
    /// <param name="pedalOnTimer">Pedal on timer in seconds.</param>
    /// <param name="pedalPiggyRotation">Pedal piggyback rotation.</param>
    /// <param name="heatingGoal">Heating goal temperature.</param>
    /// <param name="coolingGoal">Cooling goal temperature.</param>
    /// <param name="pouringGoal">Pouring goal temperature.</param>
    public void SetChocolateTemperingParameters(
        decimal tankTemp,
        decimal fountainTemp,
        decimal mixerSpeed,
        bool fountainEnabled,
        decimal moldHeaterTemp,
        decimal vibrationIntensity,
        decimal vibrationHeaterTemp,
        bool pedalEnabled,
        int pedalOnTimer,
        decimal pedalPiggyRotation,
        decimal heatingGoal,
        decimal coolingGoal,
        decimal pouringGoal)
    {
        // Validate temperature ranges for chocolate tempering
        ValidateChocolateTemperature(tankTemp, nameof(tankTemp), 20, 80);
        ValidateChocolateTemperature(fountainTemp, nameof(fountainTemp), 20, 60);
        ValidateChocolateTemperature(moldHeaterTemp, nameof(moldHeaterTemp), 15, 40);
        ValidateChocolateTemperature(vibrationHeaterTemp, nameof(vibrationHeaterTemp), 15, 40);
        ValidateChocolateTemperature(heatingGoal, nameof(heatingGoal), 20, 80);
        ValidateChocolateTemperature(coolingGoal, nameof(coolingGoal), 15, 35);
        ValidateChocolateTemperature(pouringGoal, nameof(pouringGoal), 20, 60);

        // Validate percentage ranges
        ValidatePercentage(mixerSpeed, nameof(mixerSpeed));
        ValidatePercentage(vibrationIntensity, nameof(vibrationIntensity));

        // Validate timer
        if (pedalOnTimer < 0 || pedalOnTimer > 300)
            throw new ArgumentException("Pedal on timer must be between 0 and 300 seconds.", nameof(pedalOnTimer));

        // Set all parameters
        TankTemperature = tankTemp;
        FountainTemperature = fountainTemp;
        MixerSpeed = mixerSpeed;
        FountainEnabled = fountainEnabled;
        MoldHeaterTemperature = moldHeaterTemp;
        VibrationIntensity = vibrationIntensity;
        VibrationHeaterTemperature = vibrationHeaterTemp;
        PedalEnabled = pedalEnabled;
        PedalOnTimerSeconds = pedalOnTimer;
        PedalPiggyRotation = pedalPiggyRotation;
        HeatingGoal = heatingGoal;
        CoolingGoal = coolingGoal;
        PouringGoal = pouringGoal;

        // Also set legacy temperature properties for backward compatibility
        HeatingTemperature = tankTemp;
        CoolingTemperature = coolingGoal;
        PouringTemperature = pouringGoal;

        LastModifiedAt = DateTime.UtcNow;

        // Increment version when parameters change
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
        AddStep(stepNumber, description, durationMinutes, targetTemperature, null);
    }

    /// <summary>
    /// Adds a step to the recipe with machine information.
    /// </summary>
    /// <param name="stepNumber">The step number.</param>
    /// <param name="description">The step description.</param>
    /// <param name="durationMinutes">The step duration.</param>
    /// <param name="targetTemperature">The target temperature for this step.</param>
    /// <param name="machineId">The machine ID for this step (required for step 1).</param>
    /// <exception cref="InvalidOperationException">Thrown when step number already exists or first step lacks machine ID.</exception>
    public void AddStep(int stepNumber, string description, int durationMinutes, decimal? targetTemperature, Guid? machineId)
    {
        if (_steps.Any(s => s.StepNumber == stepNumber))
            throw new InvalidOperationException($"Step {stepNumber} already exists.");

        // First step must be connected to the target machine
        if (stepNumber == 1)
        {
            var effectiveMachineId = machineId ?? TargetMachineId;
            if (effectiveMachineId == Guid.Empty)
                throw new InvalidOperationException("First step must be connected to a machine.");

            // Update target machine if provided
            if (machineId.HasValue && machineId.Value != Guid.Empty)
            {
                TargetMachineId = machineId.Value;
            }
        }

        var step = new RecipeStep(this, stepNumber, description, durationMinutes, targetTemperature, machineId);
        _steps.Add(step);
        LastModifiedAt = DateTime.UtcNow;

        // Recalculate total cycle time
        EstimatedCycleTimeMinutes = _steps.Sum(s => s.DurationMinutes);

        // Raise domain event
        var @event = new RecipeStepAddedEvent(
            Id,
            Code,
            stepNumber,
            description,
            durationMinutes,
            targetTemperature,
            _steps.Count,
            EstimatedCycleTimeMinutes);
        AddDomainEvent(@event);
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

    /// <summary>
    /// Validates a chocolate temperature parameter.
    /// </summary>
    /// <param name="temperature">The temperature to validate.</param>
    /// <param name="parameterName">The parameter name for error messages.</param>
    /// <param name="minTemp">Minimum allowed temperature.</param>
    /// <param name="maxTemp">Maximum allowed temperature.</param>
    private static void ValidateChocolateTemperature(decimal temperature, string parameterName, decimal minTemp, decimal maxTemp)
    {
        if (temperature < minTemp || temperature > maxTemp)
            throw InvalidRecipeTemperatureException.OutOfRange(parameterName, temperature, minTemp, maxTemp);
    }

    /// <summary>
    /// Validates a percentage parameter.
    /// </summary>
    /// <param name="percentage">The percentage to validate.</param>
    /// <param name="parameterName">The parameter name for error messages.</param>
    private static void ValidatePercentage(decimal percentage, string parameterName)
    {
        if (percentage < 0 || percentage > 100)
            throw new ArgumentException($"{parameterName} must be between 0% and 100%. Got: {percentage}%", parameterName);
    }

    /// <summary>
    /// Validates if the recipe parameters are suitable for chocolate tempering.
    /// </summary>
    /// <returns>True if the recipe is valid for chocolate tempering.</returns>
    public bool IsValidForChocolateTemplering()
    {
        // Check temperature sequence for proper chocolate tempering
        if (TankTemperature <= CoolingGoal)
            return false;

        if (PouringGoal <= CoolingGoal)
            return false;

        if (PouringGoal >= TankTemperature)
            return false;

        // Check that fountain temperature is reasonable for chocolate flow
        if (FountainTemperature < 25 || FountainTemperature > 45)
            return false;

        return true;
    }

    /// <summary>
    /// Gets a summary of the chocolate tempering process.
    /// </summary>
    /// <returns>A string describing the tempering process.</returns>
    public string GetTemperingProcessSummary()
    {
        return $"Chocolate Tempering Process: " +
               $"Heat to {TankTemperature}°C → " +
               $"Cool to {CoolingGoal}°C → " +
               $"Reheat to {PouringGoal}°C → " +
               $"Pour at {FountainTemperature}°C " +
               $"(Mixer: {MixerSpeed}%, Vibration: {VibrationIntensity}%)";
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
    /// Gets the machine ID for this step (optional, required for step 1).
    /// </summary>
    public Guid? MachineId { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeStep"/> class.
    /// </summary>
    internal RecipeStep(Recipe recipe, int stepNumber, string description, int durationMinutes, decimal? targetTemperature)
        : this(recipe, stepNumber, description, durationMinutes, targetTemperature, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeStep"/> class with machine information.
    /// </summary>
    internal RecipeStep(Recipe recipe, int stepNumber, string description, int durationMinutes, decimal? targetTemperature, Guid? machineId)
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
        MachineId = machineId;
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