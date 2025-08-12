using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;

namespace NexusCore.Domain.Machines.Entities;

public class Machine : BaseEntity
{
    public string SerialNumber { get; private set; } = default!;
    public string ModelNumber { get; private set; } = default!;
    public string Status { get; private set; } = default!;
    public bool IsActive { get; private set; }
    public DateTime CreatedDate { get; private set; }
    public DateTime? InstallationDate { get; private set; }
    public DateTime? LastMaintenanceDate { get; private set; }

    // Foreign Keys
    public int BranchRef { get; private set; }
    public int MachineTypeRef { get; private set; }

    // Navigation Properties
    public virtual Branch Branch { get; private set; } = default!;
    public virtual MachineType Type { get; private set; } = default!;

    // Backing field for the read-only collection
    private readonly List<MachineSensor> _sensors = new List<MachineSensor>();
    public virtual IReadOnlyCollection<MachineSensor> Sensors => _sensors.AsReadOnly();

    private readonly List<MachineOperationLog> _operationLogs = new List<MachineOperationLog>();
    public virtual IReadOnlyCollection<MachineOperationLog> OperationLogs => _operationLogs.AsReadOnly();

    // EF Core requires a parameterless constructor for proxy creation.
    // It can be private or protected.
    protected Machine() { }

    // Public constructor to enforce creation rules
    public Machine(string serialNumber, string modelNumber, int branchId, int machineTypeId)
    {
        if (string.IsNullOrWhiteSpace(serialNumber))
            throw new ArgumentException("Serial number cannot be empty.", nameof(serialNumber));

        SerialNumber = serialNumber;
        ModelNumber = modelNumber;
        BranchRef = branchId;
        MachineTypeRef = machineTypeId;

        // Initial state
        Status = "Offline";
        IsActive = true;
        CreatedDate = DateTime.UtcNow;

        AddLog("Machine created.", "System");
    }

    // --- BEHAVIORS ---

    /// <summary>
    /// Brings the machine online.
    /// </summary>
    public void BringOnline()
    {
        if (Status == "Online") return; // Idempotent
        if (Status == "UnderMaintenance")
            throw new InvalidOperationException("Cannot bring a machine online during maintenance.");

        Status = "Online";
        AddLog("Machine brought online.", "System");
    }

    /// <summary>
    /// Takes the machine offline.
    /// </summary>
    public void TakeOffline()
    {
        if (Status == "Offline") return;

        Status = "Offline";
        AddLog("Machine taken offline.", "System");
    }

    /// <summary>
    /// Puts the machine into maintenance mode.
    /// </summary>
    public void StartMaintenance()
    {
        if (Status == "UnderMaintenance") return;
        if (Status != "Offline")
            throw new InvalidOperationException("Machine must be offline to start maintenance.");

        Status = "UnderMaintenance";
        LastMaintenanceDate = DateTime.UtcNow;
        AddLog("Maintenance started.", "Operator");
    }

    /// <summary>
    /// Completes maintenance and sets the machine to an offline state, ready to be brought online.
    /// </summary>
    public void CompleteMaintenance()
    {
        if (Status != "UnderMaintenance")
            throw new InvalidOperationException("Machine is not currently under maintenance.");

        Status = "Offline";
        AddLog("Maintenance completed.", "Operator");
    }

    /// <summary>
    /// Associates a new sensor with this machine.
    /// </summary>
    public void AddSensor(MachineSensor sensor)
    {
        if (sensor == null) throw new ArgumentNullException(nameof(sensor));

        // Prevent adding duplicates
        if (!_sensors.Any(s => s.Name.Equals(sensor.Name)))
        {
            _sensors.Add(sensor);
            AddLog($"Sensor '{sensor.Name}' added to machine.", "Configuration");
        }
    }

    /// <summary>
    /// Deactivates the machine, effectively soft-deleting it.
    /// </summary>
    public void Deactivate()
    {
        if (!IsActive) return;
        if (Status != "Offline")
            throw new InvalidOperationException("Machine must be offline before deactivation.");

        IsActive = false;
        AddLog("Machine has been deactivated.", "System");
    }

    /// <summary>
    /// Private helper to standardize logging within the machine entity.
    /// </summary>
    private void AddLog(string description, string eventType, string severity = "Info")
    {
        var log = new MachineOperationLog(machine, eventType, description, severity);
        _operationLogs.Add(log);
    }
}
