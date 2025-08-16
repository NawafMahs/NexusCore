using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Exceptions;

/// <summary>
/// Exception thrown when a machine's maintenance is overdue.
/// </summary>
public sealed class MachineMaintenanceOverdueException : DomainException
{
    /// <summary>
    /// The machine ID.
    /// </summary>
    public Guid MachineId { get; }

    /// <summary>
    /// The machine serial number.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// When the last maintenance was performed.
    /// </summary>
    public DateTime? LastMaintenanceDate { get; }

    /// <summary>
    /// When the next maintenance was due.
    /// </summary>
    public DateTime NextMaintenanceDate { get; }

    /// <summary>
    /// How many days overdue.
    /// </summary>
    public int DaysOverdue { get; }

    /// <summary>
    /// The maintenance interval in hours.
    /// </summary>
    public int MaintenanceIntervalHours { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineMaintenanceOverdueException"/> class.
    /// </summary>
    public MachineMaintenanceOverdueException(
        Guid machineId,
        string serialNumber,
        DateTime? lastMaintenanceDate,
        DateTime nextMaintenanceDate,
        int maintenanceIntervalHours)
        : base(
            GetMessage(serialNumber, nextMaintenanceDate),
            "MACHINE_MAINTENANCE_OVERDUE")
    {
        MachineId = machineId;
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        LastMaintenanceDate = lastMaintenanceDate;
        NextMaintenanceDate = nextMaintenanceDate;
        MaintenanceIntervalHours = maintenanceIntervalHours;
        DaysOverdue = (int)(DateTime.UtcNow - nextMaintenanceDate).TotalDays;
        
        WithDetail("MachineId", machineId)
            .WithDetail("SerialNumber", serialNumber)
            .WithDetail("DaysOverdue", DaysOverdue)
            .WithDetail("NextMaintenanceDate", nextMaintenanceDate.ToString("yyyy-MM-dd"));
        
        if (lastMaintenanceDate.HasValue)
        {
            WithDetail("LastMaintenanceDate", lastMaintenanceDate.Value.ToString("yyyy-MM-dd"));
        }
    }

    private static string GetMessage(string serialNumber, DateTime nextMaintenanceDate)
    {
        var daysOverdue = (int)(DateTime.UtcNow - nextMaintenanceDate).TotalDays;
        
        if (daysOverdue == 0)
        {
            return $"Machine '{serialNumber}' maintenance is due today.";
        }
        
        return $"Machine '{serialNumber}' maintenance is overdue by {daysOverdue} day(s). " +
               $"Maintenance was due on {nextMaintenanceDate:yyyy-MM-dd}.";
    }
}


