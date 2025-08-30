using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents a type/category of machines with specific characteristics.
/// </summary>
public class MachineType : BaseEntity
{
    private readonly List<Machine> _machines = new();

    /// <summary>
    /// Gets the type name (e.g., "Chocolate Melter", "Cooling Unit").
    /// </summary>
    public string TypeName { get; private set; } = default!;

    /// <summary>
    /// Gets the detailed description of this machine type.
    /// </summary>
    public string Description { get; private set; } = default!;

    /// <summary>
    /// Gets whether this machine type is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets when this machine type was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the maximum operating temperature for this type (optional).
    /// </summary>
    public decimal? MaxOperatingTemp { get; private set; }

    /// <summary>
    /// Gets the minimum operating temperature for this type (optional).
    /// </summary>
    public decimal? MinOperatingTemp { get; private set; }

    /// <summary>
    /// Gets the maintenance interval in hours for this machine type.
    /// </summary>
    public int MaintenanceIntervalHours { get; private set; }

    /// <summary>
    /// Gets the manufacturer name.
    /// </summary>
    public string Manufacturer { get; private set; } = default!;

    /// <summary>
    /// Gets the model series.
    /// </summary>
    public string ModelSeries { get; private set; } = default!;

    /// <summary>
    /// Gets the maximum power capacity in watts.
    /// </summary>
    public decimal MaxPowerCapacity { get; private set; }

    /// <summary>
    /// Gets the voltage range.
    /// </summary>
    public string VoltageRange { get; private set; } = default!;

    /// <summary>
    /// Gets the frequency range.
    /// </summary>
    public string FrequencyRange { get; private set; } = default!;

    /// <summary>
    /// Gets the weight in kilograms.
    /// </summary>
    public decimal Weight { get; private set; }

    /// <summary>
    /// Gets the dimensions.
    /// </summary>
    public string Dimensions { get; private set; } = default!;

    /// <summary>
    /// Gets the safety features.
    /// </summary>
    public string SafetyFeatures { get; private set; } = default!;

    /// <summary>
    /// Gets the maintenance requirements.
    /// </summary>
    public string MaintenanceRequirements { get; private set; } = default!;

    /// <summary>
    /// Gets when this machine type was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// Gets the machines of this type.
    /// </summary>
    public IReadOnlyCollection<Machine> Machines => _machines.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineType"/> class.
    /// </summary>
    /// <param name="typeName">The name of the machine type.</param>
    /// <param name="description">The description of the machine type.</param>
    /// <param name="maintenanceIntervalHours">The maintenance interval in hours.</param>
    public MachineType(string typeName, string description, int maintenanceIntervalHours = 720) // Default 30 days
    {
        SetTypeName(typeName);
        SetDescription(description);
        SetMaintenanceInterval(maintenanceIntervalHours);
        
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineType"/> class with full specifications.
    /// </summary>
    /// <param name="typeName">The name of the machine type.</param>
    /// <param name="description">The description of the machine type.</param>
    /// <param name="manufacturer">The manufacturer name.</param>
    /// <param name="modelSeries">The model series.</param>
    /// <param name="maxPowerCapacity">The maximum power capacity in watts.</param>
    /// <param name="voltageRange">The voltage range.</param>
    /// <param name="frequencyRange">The frequency range.</param>
    /// <param name="weight">The weight in kilograms.</param>
    /// <param name="dimensions">The dimensions.</param>
    /// <param name="safetyFeatures">The safety features.</param>
    /// <param name="maintenanceRequirements">The maintenance requirements.</param>
    public MachineType(
        string typeName,
        string description,
        string manufacturer,
        string modelSeries,
        decimal maxPowerCapacity,
        string voltageRange,
        string frequencyRange,
        decimal weight,
        string dimensions,
        string safetyFeatures,
        string maintenanceRequirements)
    {
        SetTypeName(typeName);
        SetDescription(description);
        Manufacturer = manufacturer.Trim();
        ModelSeries = modelSeries.Trim();
        MaxPowerCapacity = maxPowerCapacity;
        VoltageRange = voltageRange.Trim();
        FrequencyRange = frequencyRange.Trim();
        Weight = weight;
        Dimensions = dimensions.Trim();
        SafetyFeatures = safetyFeatures.Trim();
        MaintenanceRequirements = maintenanceRequirements.Trim();
        MaintenanceIntervalHours = 720; // Default 30 days
        
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected MachineType() { }

    /// <summary>
    /// Updates the type name.
    /// </summary>
    /// <param name="typeName">The new type name.</param>
    /// <exception cref="ArgumentException">Thrown when typeName is null or whitespace.</exception>
    public void SetTypeName(string typeName)
    {
        if (string.IsNullOrWhiteSpace(typeName))
            throw new ArgumentException("Machine type name cannot be empty.", nameof(typeName));

        TypeName = typeName.Trim();
    }

    /// <summary>
    /// Updates the description.
    /// </summary>
    /// <param name="description">The new description.</param>
    public void SetDescription(string description)
    {
        Description = description?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Sets the operating temperature range for this machine type.
    /// </summary>
    /// <param name="minTemp">Minimum operating temperature.</param>
    /// <param name="maxTemp">Maximum operating temperature.</param>
    /// <exception cref="ArgumentException">Thrown when min is greater than max.</exception>
    public void SetOperatingTemperatureRange(decimal minTemp, decimal maxTemp)
    {
        if (minTemp > maxTemp)
            throw new ArgumentException("Minimum temperature cannot be greater than maximum temperature.");

        MinOperatingTemp = minTemp;
        MaxOperatingTemp = maxTemp;
    }

    /// <summary>
    /// Sets the maintenance interval for this machine type.
    /// </summary>
    /// <param name="hours">The interval in hours.</param>
    /// <exception cref="ArgumentException">Thrown when hours is less than or equal to 0.</exception>
    public void SetMaintenanceInterval(int hours)
    {
        if (hours <= 0)
            throw new ArgumentException("Maintenance interval must be greater than 0 hours.", nameof(hours));

        MaintenanceIntervalHours = hours;
    }

    /// <summary>
    /// Activates this machine type.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Deactivates this machine type. Can only deactivate if no active machines exist.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when active machines exist.</exception>
    public void Deactivate()
    {
        if (_machines.Any(m => m.IsActive))
            throw new InvalidOperationException("Cannot deactivate machine type with active machines.");

        IsActive = false;
    }

    /// <summary>
    /// Registers a machine of this type.
    /// </summary>
    /// <param name="machine">The machine to register.</param>
    internal void RegisterMachine(Machine machine)
    {
        if (machine is null) throw new ArgumentNullException(nameof(machine));
        if (!_machines.Contains(machine))
        {
            _machines.Add(machine);
        }
    }

    /// <summary>
    /// Unregisters a machine from this type.
    /// </summary>
    /// <param name="machine">The machine to unregister.</param>
    internal void UnregisterMachine(Machine machine)
    {
        if (machine is null) throw new ArgumentNullException(nameof(machine));
        _machines.Remove(machine);
    }

    /// <summary>
    /// Gets the count of active machines of this type.
    /// </summary>
    public int GetActiveMachineCount()
    {
        return _machines.Count(m => m.IsActive);
    }


    /// <summary>
    /// Updates the machine type details.
    /// </summary>
    /// <param name="typeName">The new type name.</param>
    /// <param name="description">The new description.</param>
    /// <param name="manufacturer">The new manufacturer.</param>
    /// <param name="modelSeries">The new model series.</param>
    /// <param name="maxPowerCapacity">The new maximum power capacity.</param>
    /// <param name="voltageRange">The new voltage range.</param>
    /// <param name="frequencyRange">The new frequency range.</param>
    /// <param name="weight">The new weight.</param>
    /// <param name="dimensions">The new dimensions.</param>
    /// <param name="safetyFeatures">The new safety features.</param>
    /// <param name="maintenanceRequirements">The new maintenance requirements.</param>
    public void UpdateDetails(
        string typeName,
        string description,
        string manufacturer,
        string modelSeries,
        decimal maxPowerCapacity,
        string voltageRange,
        string frequencyRange,
        decimal weight,
        string dimensions,
        string safetyFeatures,
        string maintenanceRequirements)
    {
        if (string.IsNullOrWhiteSpace(typeName))
            throw new ArgumentException("Type name cannot be null or empty.", nameof(typeName));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty.", nameof(description));

        if (string.IsNullOrWhiteSpace(manufacturer))
            throw new ArgumentException("Manufacturer cannot be null or empty.", nameof(manufacturer));

        if (string.IsNullOrWhiteSpace(modelSeries))
            throw new ArgumentException("Model series cannot be null or empty.", nameof(modelSeries));

        if (maxPowerCapacity <= 0)
            throw new ArgumentException("Maximum power capacity must be greater than zero.", nameof(maxPowerCapacity));

        if (string.IsNullOrWhiteSpace(voltageRange))
            throw new ArgumentException("Voltage range cannot be null or empty.", nameof(voltageRange));

        if (string.IsNullOrWhiteSpace(frequencyRange))
            throw new ArgumentException("Frequency range cannot be null or empty.", nameof(frequencyRange));

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero.", nameof(weight));

        if (string.IsNullOrWhiteSpace(dimensions))
            throw new ArgumentException("Dimensions cannot be null or empty.", nameof(dimensions));

        if (string.IsNullOrWhiteSpace(safetyFeatures))
            throw new ArgumentException("Safety features cannot be null or empty.", nameof(safetyFeatures));

        if (string.IsNullOrWhiteSpace(maintenanceRequirements))
            throw new ArgumentException("Maintenance requirements cannot be null or empty.", nameof(maintenanceRequirements));

        TypeName = typeName.Trim();
        Description = description.Trim();
        Manufacturer = manufacturer.Trim();
        ModelSeries = modelSeries.Trim();
        MaxPowerCapacity = maxPowerCapacity;
        VoltageRange = voltageRange.Trim();
        FrequencyRange = frequencyRange.Trim();
        Weight = weight;
        Dimensions = dimensions.Trim();
        SafetyFeatures = safetyFeatures.Trim();
        MaintenanceRequirements = maintenanceRequirements.Trim();
        
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a new machine type.
    /// </summary>
    /// <param name="typeName">The machine type name.</param>
    /// <param name="description">The machine type description.</param>
    /// <param name="manufacturer">The manufacturer name.</param>
    /// <param name="modelSeries">The model series.</param>
    /// <param name="maxPowerCapacity">The maximum power capacity in watts.</param>
    /// <param name="voltageRange">The voltage range.</param>
    /// <param name="frequencyRange">The frequency range.</param>
    /// <param name="weight">The weight in kilograms.</param>
    /// <param name="dimensions">The dimensions.</param>
    /// <param name="safetyFeatures">The safety features.</param>
    /// <param name="maintenanceRequirements">The maintenance requirements.</param>
    /// <returns>A new machine type instance.</returns>
    public static MachineType Create(
        string typeName,
        string description,
        string manufacturer,
        string modelSeries,
        decimal maxPowerCapacity,
        string voltageRange,
        string frequencyRange,
        decimal weight,
        string dimensions,
        string safetyFeatures,
        string maintenanceRequirements)
    {
        if (string.IsNullOrWhiteSpace(typeName))
            throw new ArgumentException("Type name cannot be null or empty.", nameof(typeName));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty.", nameof(description));

        if (string.IsNullOrWhiteSpace(manufacturer))
            throw new ArgumentException("Manufacturer cannot be null or empty.", nameof(manufacturer));

        if (string.IsNullOrWhiteSpace(modelSeries))
            throw new ArgumentException("Model series cannot be null or empty.", nameof(modelSeries));

        if (maxPowerCapacity <= 0)
            throw new ArgumentException("Maximum power capacity must be greater than zero.", nameof(maxPowerCapacity));

        if (string.IsNullOrWhiteSpace(voltageRange))
            throw new ArgumentException("Voltage range cannot be null or empty.", nameof(voltageRange));

        if (string.IsNullOrWhiteSpace(frequencyRange))
            throw new ArgumentException("Frequency range cannot be null or empty.", nameof(frequencyRange));

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero.", nameof(weight));

        if (string.IsNullOrWhiteSpace(dimensions))
            throw new ArgumentException("Dimensions cannot be null or empty.", nameof(dimensions));

        if (string.IsNullOrWhiteSpace(safetyFeatures))
            throw new ArgumentException("Safety features cannot be null or empty.", nameof(safetyFeatures));

        if (string.IsNullOrWhiteSpace(maintenanceRequirements))
            throw new ArgumentException("Maintenance requirements cannot be null or empty.", nameof(maintenanceRequirements));

        return new MachineType(
            typeName.Trim(),
            description.Trim(),
            manufacturer.Trim(),
            modelSeries.Trim(),
            maxPowerCapacity,
            voltageRange.Trim(),
            frequencyRange.Trim(),
            weight,
            dimensions.Trim(),
            safetyFeatures.Trim(),
            maintenanceRequirements.Trim());
    }
}
