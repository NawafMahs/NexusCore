using NexusCore.Domain.Common;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Machines.Events;
using NexusCore.Domain.Machines.Exceptions;
using NexusCore.Domain.Machines.ValueObjects;
using NexusCore.Domain.Recipes.Entities;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents a physical machine in the system with operational capabilities.
/// Aggregate root for the Machine aggregate.
/// </summary>
public class Machine : AggregateRoot
{
    public string Name { get; set; } = default!;

    /// <summary>
    /// Gets the unique serial number of the machine.
    /// </summary>
    public string SerialNumber { get; private set; } = default!;

    /// <summary>
    /// Gets the model number of the machine.
    /// </summary>
    public string ModelNumber { get; private set; } = default!;

    /// <summary>
    /// Gets the current operational status of the machine.
    /// </summary>
    public MachineStatus Status { get; private set; } = default!;

    /// <summary>
    /// Gets whether this machine is active in the system.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets when this machine was created in the system.
    /// </summary>
    public DateTime CreatedDate { get; private set; }

    /// <summary>
    /// Gets when this machine was installed at the branch.
    /// </summary>
    public DateTime? InstallationDate { get; private set; }

    /// <summary>
    /// Gets when this machine was last maintained.
    /// </summary>
    public DateTime? LastMaintenanceDate { get; private set; }

    /// <summary>
    /// Gets the next scheduled maintenance date.
    /// </summary>
    public DateTime? NextMaintenanceDate { get; private set; }

    public Guid? RecipeRef { get; set; }
    /// <summary>
    /// Gets the current recipe being used (if any).
    /// </summary>
    public Recipe? CurrentRecipe { get; private set; }   

    

    /// <summary>
    /// Gets the total operating hours of the machine.
    /// </summary>
    public decimal TotalOperatingHours { get; private set; }   

    // Foreign Keys
    public Guid BranchRef { get; private set; }
    public Guid MachineTypeRef { get; private set; }
   

    // Navigation Properties
    public virtual Branch Branch { get; private set; } = default!;
    public virtual MachineType MachineType { get; private set; } = default!;
    

    /// <summary>
    /// Gets the sensors attached to this machine.
    /// </summary>
    public ICollection<MachineSensor> Sensors { get; set; } = new List<MachineSensor>();

    /// <summary>
    /// Gets the operation logs for this machine.
    /// </summary>
    public ICollection<MachineOperationLog> OperationLogs { get; set; } = new List<MachineOperationLog>();

    /// <summary>
    /// Gets the recipes compatible with this machine.
    /// </summary>
    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();

    public ICollection<MachineOutput> MachineOutputs { get; set; } = new List<MachineOutput>();
    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected Machine() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Machine"/> class.
    /// </summary>
    /// <param name="serialNumber">The unique serial number.</param>
    /// <param name="modelNumber">The model number.</param>
    /// <param name="branch">The branch where the machine is located.</param>
    /// <param name="machineType">The type of machine.</param>
    public Machine(string name, string serialNumber, string modelNumber, Branch branch, MachineType machineType)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException("name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(serialNumber))
            throw new ArgumentException("Serial number cannot be empty.", nameof(serialNumber));
        if (string.IsNullOrWhiteSpace(modelNumber))
            throw new ArgumentException("Model number cannot be empty.", nameof(modelNumber));

        Name = name.Trim();
        SerialNumber = serialNumber.Trim();
        ModelNumber = modelNumber.Trim();

        Branch = branch ?? throw new ArgumentNullException(nameof(branch));
        BranchRef = branch.Id;

        MachineType = machineType ?? throw new ArgumentNullException(nameof(machineType));
        MachineTypeRef = machineType.Id;

        // Initial state
        Status = MachineStatus.Offline;
        IsActive = true;
        CreatedDate = DateTime.UtcNow;
        TotalOperatingHours = 0;
        //TotalBatchesProduced = 0;

        AddLog("Machine created", EventTypeEnum.MachineStart, "System");

        // Register with machine type
        machineType.RegisterMachine(this);
    }

    // --- BEHAVIORS ---

    /// <summary>
    /// Brings the machine online.
    /// </summary>
    /// <param name="operator">Who is bringing the machine online.</param>
    /// <exception cref="InvalidOperationException">Thrown when transition is not valid.</exception>
    public void BringOnline(string @operator)
    {
        var previousStatus = Status;
        TransitionToStatus(MachineStatus.Online, @operator);
        AddLog("Machine brought online", EventTypeEnum.MachineStart, @operator);

        //// Raise domain event
        //var @event = new MachineBroughtOnlineEvent(
        //    Id,
        //    SerialNumber,
        //    previousStatus.Name,
        //    @operator,
        //   // MachineTypeRef,
        //    BranchRef);
        //AddDomainEvent(@event);
    }

    /// <summary>
    /// Takes the machine offline.
    /// </summary>
    /// <param name="operator">Who is taking the machine offline.</param>
    /// <param name="reason">The reason for taking offline.</param>
    public void TakeOffline(string @operator, string? reason = null)
    {
        var previousStatus = Status;
        var productionWasStopped = false;

        // Stop production if ongoing
        if (Status.Equals(MachineStatus.Producing))
        {
            productionWasStopped = true;
            StopProduction(@operator, "Machine taken offline");
        }

        TransitionToStatus(MachineStatus.Offline, @operator);

        var logMessage = string.IsNullOrEmpty(reason)
            ? "Machine taken offline"
            : $"Machine taken offline: {reason}";
        AddLog(logMessage, EventTypeEnum.MachineStop, @operator);

        // Raise domain event
        var @event = new MachineTakenOfflineEvent(
            Id,
            SerialNumber,
            previousStatus.Name,
            reason,
            @operator,
            productionWasStopped,
            TotalOperatingHours);
        AddDomainEvent(@event);
    }

    /// <summary>
    /// Starts the machine startup sequence.
    /// </summary>
    /// <param name="operator">Who is starting the machine.</param>
    public void StartUp(string @operator)
    {
        TransitionToStatus(MachineStatus.Starting, @operator);
        AddLog("Machine startup initiated", EventTypeEnum.MachineStart, @operator);
    }

    /// <summary>
    /// Completes the startup sequence and transitions to idle.
    /// </summary>
    /// <param name="operator">Who is completing the startup.</param>
    public void CompleteStartup(string @operator)
    {
        if (!Status.Equals(MachineStatus.Starting))
        {
            throw new InvalidMachineStateException(
                Id,
                Status.Name,
                "CompleteStartup",
                MachineStatus.Starting.Name);
        }

        TransitionToStatus(MachineStatus.Idle, @operator);
        AddLog("Machine startup completed", EventTypeEnum.MachineStart, @operator);
    }

    /// <summary>
    /// Puts the machine into maintenance mode.
    /// </summary>
    /// <param name="technician">The technician performing maintenance.</param>
    /// <param name="description">Description of the maintenance.</param>
    /// <exception cref="InvalidOperationException">Thrown when machine is not offline.</exception>
    public void StartMaintenance(string technician, string description)
    {
        if (!Status.Equals(MachineStatus.Offline))
            throw new InvalidOperationException("Machine must be offline to start maintenance.");

        TransitionToStatus(MachineStatus.UnderMaintenance, technician);
        LastMaintenanceDate = DateTime.UtcNow;
        CalculateNextMaintenanceDate();

        var log = MachineOperationLog.CreateMaintenanceLog(this, description, technician, true);
        OperationLogs.Add(log);
    }

    /// <summary>
    /// Completes maintenance and sets the machine to an offline state.
    /// </summary>
    /// <param name="technician">The technician completing maintenance.</param>
    /// <param name="notes">Maintenance completion notes.</param>
    /// <exception cref="InvalidOperationException">Thrown when not under maintenance.</exception>
    public void CompleteMaintenance(string technician, string notes)
    {
        if (!Status.Equals(MachineStatus.UnderMaintenance))
            throw new InvalidOperationException("Machine is not currently under maintenance.");

        TransitionToStatus(MachineStatus.Offline, technician);

        var log = MachineOperationLog.CreateMaintenanceLog(this, notes, technician, false);
        OperationLogs.Add(log);
    }

    /// <summary>
    /// Starts production with a recipe.
    /// </summary>
    /// <param name="recipe">The recipe to use.</param>
    /// <param name="batchNumber">The batch number.</param>
    /// <param name="operator">Who is starting production.</param>
    /// <exception cref="InvalidOperationException">Thrown when machine cannot start production.</exception>
    public void StartProduction(Recipe recipe, string batchNumber, string @operator)
    {
        if (recipe == null) throw new ArgumentNullException(nameof(recipe));
        if (string.IsNullOrWhiteSpace(batchNumber))
            throw new ArgumentException("Batch number cannot be empty.", nameof(batchNumber));

        if (!Status.CanStartProduction())
            throw new InvalidOperationException($"Cannot start production in {Status} status.");

        if (!recipe.CanBeUsedForProduction())
            throw new InvalidOperationException("Recipe is not approved or active for production.");

        // Check if recipe is compatible with this machine
        if (!Recipes.Contains(recipe))
            throw new InvalidOperationException("Recipe is not compatible with this machine.");

        CurrentRecipe = recipe;
        //CurrentBatchNumber = batchNumber.Trim();
        //ProductionStartedAt = DateTime.UtcNow;

        TransitionToStatus(MachineStatus.Producing, @operator);

        var log = MachineOperationLog.CreateProductionLog(this, recipe.Id, batchNumber, true);
        OperationLogs.Add(log);
    }

    /// <summary>
    /// Stops the current production.
    /// </summary>
    /// <param name="operator">Who is stopping production.</param>
    /// <param name="reason">The reason for stopping.</param>
    public void StopProduction(string @operator, string? reason = null)
    {
        if (!Status.Equals(MachineStatus.Producing))
            return; // Idempotent

        //var productionDuration = ProductionStartedAt.HasValue
        //    ? (DateTime.UtcNow - ProductionStartedAt.Value).TotalHours
        //    : 0;

        //TotalOperatingHours += (decimal)productionDuration;
        //TotalBatchesProduced++;

        //if (CurrentRecipe != null && CurrentBatchNumber != null)
        //{
        //    var log = MachineOperationLog.CreateProductionLog(this, CurrentRecipe.Id, CurrentBatchNumber, false);
        //    OperationLogs.Add(log);
        //}

        //CurrentRecipe = null;
        //CurrentBatchNumber = null;
        //ProductionStartedAt = null;

        TransitionToStatus(MachineStatus.Idle, @operator);

        if (!string.IsNullOrEmpty(reason))
        {
            AddLog($"Production stopped: {reason}", EventTypeEnum.ProductionComplete, @operator);
        }
    }

    /// <summary>
    /// Reports an error on the machine.
    /// </summary>
    /// <param name="errorDescription">Description of the error.</param>
    /// <param name="errorCode">Error code if available.</param>
    /// <param name="detectedBy">Who or what detected the error.</param>
    public void ReportError(string errorDescription, string? errorCode, string detectedBy)
    {
        if (string.IsNullOrWhiteSpace(errorDescription))
            throw new ArgumentException("Error description cannot be empty.", nameof(errorDescription));

        TransitionToStatus(MachineStatus.Error, detectedBy);

        var log = MachineOperationLog.CreateError(
            this,
            EventTypeEnum.SystemError,
            errorDescription,
            detectedBy,
            errorCode);
        OperationLogs.Add(log);
    }

    /// <summary>
    /// Clears the error state and attempts recovery.
    /// </summary>
    /// <param name="technician">Who is clearing the error.</param>
    /// <param name="resolution">How the error was resolved.</param>
    public void ClearError(string technician, string resolution)
    {
        if (!Status.Equals(MachineStatus.Error))
            throw new InvalidOperationException("Machine is not in error state.");

        TransitionToStatus(MachineStatus.Offline, technician);
        AddLog($"Error cleared: {resolution}", EventTypeEnum.SystemError, technician, SeverityLevelEnum.Info);
    }

    /// <summary>
    /// Marks the machine as installed at the branch.
    /// </summary>
    /// <param name="installationDate">When the machine was installed.</param>
    /// <param name="installedBy">Who installed the machine.</param>
    public void MarkAsInstalled(DateTime installationDate, string installedBy)
    {
        if (InstallationDate.HasValue)
            throw new InvalidOperationException("Machine is already marked as installed.");

        InstallationDate = installationDate;
        CalculateNextMaintenanceDate();
        AddLog("Machine installed at branch", EventTypeEnum.MachineStart, installedBy);
    }

    /// <summary>
    /// Sets the installation date for the machine.
    /// </summary>
    /// <param name="installationDate">When the machine was installed.</param>
    public void SetInstallationDate(DateOnly installationDate)
    {
        InstallationDate = installationDate.ToDateTime(TimeOnly.MinValue);
        CalculateNextMaintenanceDate();
        AddLog($"Installation date set to {installationDate:yyyy-MM-dd}", EventTypeEnum.SettingChange, "System");
    }

    /// <summary>
    /// Associates a new sensor with this machine.
    /// </summary>
    /// <param name="sensor">The sensor to add.</param>
    /// <exception cref="ArgumentNullException">Thrown when sensor is null.</exception>
    public void AddSensor(MachineSensor sensor)
    {
        if (sensor == null) throw new ArgumentNullException(nameof(sensor));

        // Prevent adding duplicates
        if (Sensors.Any(s => s.Id == sensor.Id))
            return;

        Sensors.Add(sensor);
        AddLog($"Sensor '{sensor.Name}' added to machine", EventTypeEnum.SettingChange, "System");
    }

    /// <summary>
    /// Removes a sensor from this machine.
    /// </summary>
    /// <param name="sensorId">The ID of the sensor to remove.</param>
    /// <param name="removedBy">Who is removing the sensor.</param>
    public void RemoveSensor(Guid sensorId, string removedBy)
    {
        var sensor = Sensors.FirstOrDefault(s => s.Id == sensorId);
        if (sensor != null)
        {
            Sensors.Remove(sensor);
            AddLog($"Sensor '{sensor.Name}' removed from machine", EventTypeEnum.SettingChange, removedBy);
        }
    }

    /// <summary>
    /// Associates a recipe with this machine.
    /// </summary>
    /// <param name="recipe">The recipe to add.</param>
    /// <exception cref="ArgumentNullException">Thrown when recipe is null.</exception>
    public void AddRecipe(Recipe recipe)
    {
        if (recipe == null) throw new ArgumentNullException(nameof(recipe));

        // Prevent adding duplicates
        if (Recipes.Any(r => r.Id == recipe.Id))
            return;

        Recipes.Add(recipe);
        AddLog($"Recipe '{recipe.Name}' added to machine", EventTypeEnum.SettingChange, "System");
    }

    /// <summary>
    /// Removes a recipe from this machine.
    /// </summary>
    /// <param name="recipeId">The ID of the recipe to remove.</param>
    /// <param name="removedBy">Who is removing the recipe.</param>
    public void RemoveRecipe(Guid recipeId, string removedBy)
    {
        var recipe = Recipes.FirstOrDefault(r => r.Id == recipeId);
        if (recipe != null)
        {
            // Can't remove a recipe that's currently in use
            if (CurrentRecipe != null && CurrentRecipe.Id == recipeId)
                throw new InvalidOperationException("Cannot remove a recipe that is currently in use.");

            Recipes.Remove(recipe);
            AddLog($"Recipe '{recipe.Name}' removed from machine", EventTypeEnum.SettingChange, removedBy);
        }
    }

    /// <summary>
    /// Gets all sensors that need calibration.
    /// </summary>
    public IEnumerable<MachineSensor> GetSensorsRequiringCalibration()
    {
        return Sensors.Where(s => s.IsActive && s.IsCalibrationDue());
    }

    /// <summary>
    /// Checks if the machine requires maintenance.
    /// </summary>
    public bool IsMaintenanceDue()
    {
        if (!NextMaintenanceDate.HasValue)
            return true;

        return DateTime.UtcNow >= NextMaintenanceDate.Value;
    }

    /// <summary>
    /// Deactivates the machine, effectively soft-deleting it.
    /// </summary>
    /// <param name="deactivatedBy">Who is deactivating the machine.</param>
    /// <param name="reason">The reason for deactivation.</param>
    /// <exception cref="InvalidOperationException">Thrown when machine is not offline.</exception>
    public void Deactivate(string deactivatedBy, string reason)
    {
        if (!IsActive) return; // Idempotent

        if (!Status.Equals(MachineStatus.Offline))
            throw new InvalidOperationException("Machine must be offline before deactivation.");

        IsActive = false;
        AddLog($"Machine deactivated: {reason}", EventTypeEnum.MachineStop, deactivatedBy);

        // Unregister from machine type
        //Type?.UnregisterMachine(this);
    }

    /// <summary>
    /// Reactivates a deactivated machine.
    /// </summary>
    /// <param name="reactivatedBy">Who is reactivating the machine.</param>
    public void Reactivate(string reactivatedBy)
    {
        if (IsActive) return; // Idempotent

        IsActive = true;
        AddLog("Machine reactivated", EventTypeEnum.MachineStart, reactivatedBy);

        // Re-register with machine type
       // Type?.RegisterMachine(this);
    }

    /// <summary>
    /// Gets recent error logs.
    /// </summary>
    /// <param name="days">Number of days to look back.</param>
    public IEnumerable<MachineOperationLog> GetRecentErrors(int days = 7)
    {
        var since = DateTime.UtcNow.AddDays(-days);
        return OperationLogs
            .Where(log => log.LogTime >= since && log.Severity >= SeverityLevelEnum.Error)
            .OrderByDescending(log => log.LogTime);
    }

    /// <summary>
    /// Gets production statistics for a time period.
    /// </summary>
    /// <param name="since">Start date for statistics.</param>
    public (int BatchCount, decimal TotalHours) GetProductionStats(DateTime since)
    {
        var productionLogs = OperationLogs
            .Where(log => log.LogTime >= since &&
                   (log.EventType == EventTypeEnum.BatchStart || log.EventType == EventTypeEnum.BatchComplete))
            .OrderBy(log => log.LogTime)
            .ToList();

        var batchCount = productionLogs.Count(log => log.EventType == EventTypeEnum.BatchComplete);
        var totalHours = 0m;

        // Calculate total production hours
        for (int i = 0; i < productionLogs.Count - 1; i++)
        {
            if (productionLogs[i].EventType == EventTypeEnum.BatchStart &&
                productionLogs[i + 1].EventType == EventTypeEnum.BatchComplete)
            {
                var duration = productionLogs[i + 1].LogTime - productionLogs[i].LogTime;
                totalHours += (decimal)duration.TotalHours;
            }
        }

        return (batchCount, totalHours);
    }

    /// <summary>
    ///  
    /// </summary>
    private void TransitionToStatus(MachineStatus newStatus, string triggeredBy)
    {
        if (!Status.CanTransitionTo(newStatus))
            throw new InvalidOperationException($"Cannot transition from {Status} to {newStatus}.");

        var oldStatus = Status;
        Status = newStatus;

        // Log the transition
        AddLog($"Status changed from {oldStatus} to {newStatus}",
               EventTypeEnum.MachineStart,
               triggeredBy,
               newStatus.RequiresAttention() ? SeverityLevelEnum.Warning : SeverityLevelEnum.Info);
    }

    /// <summary>
    /// Calculates the next maintenance date based on machine type settings.
    /// </summary>
    private void CalculateNextMaintenanceDate()
    {
        //if (LastMaintenanceDate.HasValue && Type != null)
        //{
        //    NextMaintenanceDate = LastMaintenanceDate.Value.AddHours(Type.MaintenanceIntervalHours);
        //}
        //else if (InstallationDate.HasValue && Type != null)
        //{
        //    NextMaintenanceDate = InstallationDate.Value.AddHours(Type.MaintenanceIntervalHours);
        //}
    }

    /// <summary>
    /// Adds a log entry with proper event type.
    /// </summary>
    private void AddLog(string description, EventTypeEnum eventType, string triggeredBy, SeverityLevelEnum severity = SeverityLevelEnum.Info)
    {
        var log = new MachineOperationLog(this, eventType, description, triggeredBy, severity);
        OperationLogs.Add(log);
    }
}