using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Events;

/// <summary>
/// Event raised when maintenance is completed on a machine.
/// </summary>
public sealed class MaintenanceCompletedEvent : DomainEvent
{
    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The technician who completed the maintenance.
    /// </summary>
    public string Technician { get; }

    /// <summary>
    /// Notes about the completed maintenance.
    /// </summary>
    public string Notes { get; }

    /// <summary>
    /// When the maintenance started.
    /// </summary>
    public DateTime MaintenanceStartedAt { get; }

    /// <summary>
    /// The actual duration in hours.
    /// </summary>
    public decimal ActualDurationHours { get; }

    /// <summary>
    /// The next scheduled maintenance date.
    /// </summary>
    public DateTime NextMaintenanceDate { get; }

    /// <summary>
    /// Parts that were replaced (if any).
    /// </summary>
    public List<string> PartsReplaced { get; }

    /// <summary>
    /// Issues found during maintenance.
    /// </summary>
    public List<string> IssuesFound { get; }

    /// <summary>
    /// Whether the maintenance was successful.
    /// </summary>
    public bool WasSuccessful { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MaintenanceCompletedEvent"/> class.
    /// </summary>
    public MaintenanceCompletedEvent(
        Guid machineId,
        string serialNumber,
        string technician,
        string notes,
        DateTime maintenanceStartedAt,
        decimal actualDurationHours,
        DateTime nextMaintenanceDate,
        bool wasSuccessful = true)
        : base(machineId, "Machine")
    {
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        Technician = technician ?? throw new ArgumentNullException(nameof(technician));
        Notes = notes ?? throw new ArgumentNullException(nameof(notes));
        MaintenanceStartedAt = maintenanceStartedAt;
        ActualDurationHours = actualDurationHours;
        NextMaintenanceDate = nextMaintenanceDate;
        WasSuccessful = wasSuccessful;
        PartsReplaced = new List<string>();
        IssuesFound = new List<string>();
        
        SetTriggeredBy(technician);
        AddMetadata("Duration", actualDurationHours);
        AddMetadata("Success", wasSuccessful);
    }

    /// <summary>
    /// Adds a replaced part to the event.
    /// </summary>
    /// <param name="partName">The name or description of the part.</param>
    /// <returns>The event for fluent configuration.</returns>
    public MaintenanceCompletedEvent AddReplacedPart(string partName)
    {
        if (!string.IsNullOrWhiteSpace(partName))
        {
            PartsReplaced.Add(partName);
        }
        return this;
    }

    /// <summary>
    /// Adds an issue found during maintenance.
    /// </summary>
    /// <param name="issue">The issue description.</param>
    /// <returns>The event for fluent configuration.</returns>
    public MaintenanceCompletedEvent AddIssueFound(string issue)
    {
        if (!string.IsNullOrWhiteSpace(issue))
        {
            IssuesFound.Add(issue);
        }
        return this;
    }
}

