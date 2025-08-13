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
        if (machine == null) throw new ArgumentNullException(nameof(machine));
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
        if (machine == null) throw new ArgumentNullException(nameof(machine));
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
    /// Checks if maintenance is due for any machine of this type.
    /// </summary>
    public IEnumerable<Machine> GetMachinesRequiringMaintenance()
    {
        var maintenanceThreshold = DateTime.UtcNow.AddHours(-MaintenanceIntervalHours);
        return _machines.Where(m => 
            m.IsActive && 
            (m.LastMaintenanceDate == null || m.LastMaintenanceDate < maintenanceThreshold));
    }
}
