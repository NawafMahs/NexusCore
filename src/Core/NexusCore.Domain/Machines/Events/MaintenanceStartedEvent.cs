using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Events;

/// <summary>
/// Event raised when maintenance is started on a machine.
/// </summary>
public sealed class MaintenanceStartedEvent : DomainEvent
{
    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The maintenance description.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// The technician performing the maintenance.
    /// </summary>
    public string Technician { get; }

    /// <summary>
    /// The type of maintenance (Preventive, Corrective, Emergency).
    /// </summary>
    public string MaintenanceType { get; }

    /// <summary>
    /// When the last maintenance was performed.
    /// </summary>
    public DateTime? LastMaintenanceDate { get; }

    /// <summary>
    /// The scheduled next maintenance date.
    /// </summary>
    public DateTime NextMaintenanceDate { get; }

    /// <summary>
    /// The maintenance interval in hours.
    /// </summary>
    public int MaintenanceIntervalHours { get; }

    /// <summary>
    /// Estimated duration in hours.
    /// </summary>
    public decimal? EstimatedDurationHours { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MaintenanceStartedEvent"/> class.
    /// </summary>
    public MaintenanceStartedEvent(
        Guid machineId,
        string serialNumber,
        string description,
        string technician,
        string maintenanceType,
        DateTime? lastMaintenanceDate,
        DateTime nextMaintenanceDate,
        int maintenanceIntervalHours,
        decimal? estimatedDurationHours = null)
        : base(machineId, "Machine")
    {
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Technician = technician ?? throw new ArgumentNullException(nameof(technician));
        MaintenanceType = maintenanceType ?? throw new ArgumentNullException(nameof(maintenanceType));
        LastMaintenanceDate = lastMaintenanceDate;
        NextMaintenanceDate = nextMaintenanceDate;
        MaintenanceIntervalHours = maintenanceIntervalHours;
        EstimatedDurationHours = estimatedDurationHours;
        
        SetTriggeredBy(technician);
        AddMetadata("MaintenanceType", maintenanceType);
    }
}

