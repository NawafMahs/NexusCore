using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.ValueObjects;

/// <summary>
/// Represents the operational status of a machine.
/// </summary>
public sealed class MachineStatus : ValueObject
{
    /// <summary>
    /// Machine is offline and not operational.
    /// </summary>
    public static readonly MachineStatus Offline = new("Offline", 0, false, false);
    
    /// <summary>
    /// Machine is online and operational.
    /// </summary>
    public static readonly MachineStatus Online = new("Online", 1, true, true);
    
    /// <summary>
    /// Machine is under maintenance.
    /// </summary>
    public static readonly MachineStatus UnderMaintenance = new("UnderMaintenance", 2, false, false);
    
    /// <summary>
    /// Machine is in error state.
    /// </summary>
    public static readonly MachineStatus Error = new("Error", 3, true, false);
    
    /// <summary>
    /// Machine is starting up.
    /// </summary>
    public static readonly MachineStatus Starting = new("Starting", 4, true, false);
    
    /// <summary>
    /// Machine is shutting down.
    /// </summary>
    public static readonly MachineStatus ShuttingDown = new("ShuttingDown", 5, true, false);
    
    /// <summary>
    /// Machine is in idle state (online but not producing).
    /// </summary>
    public static readonly MachineStatus Idle = new("Idle", 6, true, true);
    
    /// <summary>
    /// Machine is actively producing.
    /// </summary>
    public static readonly MachineStatus Producing = new("Producing", 7, true, true);

    private static readonly Dictionary<string, MachineStatus> _statuses = new()
    {
        { Offline.Name, Offline },
        { Online.Name, Online },
        { UnderMaintenance.Name, UnderMaintenance },
        { Error.Name, Error },
        { Starting.Name, Starting },
        { ShuttingDown.Name, ShuttingDown },
        { Idle.Name, Idle },
        { Producing.Name, Producing }
    };

    /// <summary>
    /// Gets the status name.
    /// </summary>
    public string Name { get; }
    
    /// <summary>
    /// Gets the status code.
    /// </summary>
    public int Code { get; }
    
    /// <summary>
    /// Gets whether the machine is powered in this status.
    /// </summary>
    public bool IsPowered { get; }
    
    /// <summary>
    /// Gets whether the machine can accept commands in this status.
    /// </summary>
    public bool CanAcceptCommands { get; }

    private MachineStatus(string name, int code, bool isPowered, bool canAcceptCommands)
    {
        Name = name;
        Code = code;
        IsPowered = isPowered;
        CanAcceptCommands = canAcceptCommands;
    }

    /// <summary>
    /// Creates a MachineStatus from a string name.
    /// </summary>
    /// <param name="name">The status name.</param>
    /// <returns>The corresponding MachineStatus.</returns>
    /// <exception cref="ArgumentException">Thrown when the status name is invalid.</exception>
    public static MachineStatus FromName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Status name cannot be empty.", nameof(name));

        if (_statuses.TryGetValue(name, out var status))
            return status;

        throw new ArgumentException($"Invalid machine status: {name}", nameof(name));
    }

    /// <summary>
    /// Creates a MachineStatus from a code.
    /// </summary>
    /// <param name="code">The status code.</param>
    /// <returns>The corresponding MachineStatus.</returns>
    /// <exception cref="ArgumentException">Thrown when the status code is invalid.</exception>
    public static MachineStatus FromCode(int code)
    {
        var status = _statuses.Values.FirstOrDefault(s => s.Code == code);
        if (status == null)
            throw new ArgumentException($"Invalid machine status code: {code}", nameof(code));
            
        return status;
    }

    /// <summary>
    /// Checks if a transition to another status is valid.
    /// </summary>
    /// <param name="newStatus">The target status.</param>
    /// <returns>True if the transition is valid.</returns>
    public bool CanTransitionTo(MachineStatus newStatus)
    {
        if (newStatus == null)
            throw new ArgumentNullException(nameof(newStatus));

        // Same status is always allowed (idempotent)
        if (this.Equals(newStatus))
            return true;

        // Define valid transitions
        return (Name, newStatus.Name) switch
        {
            // From Offline
            ("Offline", "Starting") => true,
            ("Offline", "UnderMaintenance") => true,
            
            // From Starting
            ("Starting", "Online") => true,
            ("Starting", "Idle") => true,
            ("Starting", "Error") => true,
            ("Starting", "Offline") => true, // Startup failed
            
            // From Online
            ("Online", "Idle") => true,
            ("Online", "Producing") => true,
            ("Online", "ShuttingDown") => true,
            ("Online", "Error") => true,
            
            // From Idle
            ("Idle", "Producing") => true,
            ("Idle", "ShuttingDown") => true,
            ("Idle", "Error") => true,
            
            // From Producing
            ("Producing", "Idle") => true,
            ("Producing", "ShuttingDown") => true,
            ("Producing", "Error") => true,
            
            // From ShuttingDown
            ("ShuttingDown", "Offline") => true,
            ("ShuttingDown", "Error") => true,
            
            // From Error
            ("Error", "Offline") => true,
            ("Error", "Starting") => true, // Attempt recovery
            
            // From UnderMaintenance
            ("UnderMaintenance", "Offline") => true,
            
            _ => false
        };
    }

    /// <summary>
    /// Gets all valid next states from the current status.
    /// </summary>
    public IEnumerable<MachineStatus> GetValidNextStates()
    {
        return _statuses.Values.Where(status => CanTransitionTo(status) && !this.Equals(status));
    }

    /// <summary>
    /// Checks if the machine can start production in this status.
    /// </summary>
    public bool CanStartProduction()
    {
        return this.Equals(Online) || this.Equals(Idle);
    }

    /// <summary>
    /// Checks if the machine requires attention in this status.
    /// </summary>
    public bool RequiresAttention()
    {
        return this.Equals(Error) || this.Equals(UnderMaintenance);
    }

    /// <summary>
    /// Gets a display color suggestion for UI (as hex color).
    /// </summary>
    public string GetDisplayColor()
    {
        return Name switch
        {
            "Offline" => "#6B7280",        // Gray
            "Online" => "#10B981",         // Green
            "UnderMaintenance" => "#F59E0B", // Amber
            "Error" => "#EF4444",          // Red
            "Starting" => "#3B82F6",       // Blue
            "ShuttingDown" => "#8B5CF6",  // Purple
            "Idle" => "#06B6D4",          // Cyan
            "Producing" => "#10B981",      // Green
            _ => "#6B7280"                 // Default Gray
        };
    }

    /// <summary>
    /// Gets a display icon suggestion for UI.
    /// </summary>
    public string GetDisplayIcon()
    {
        return Name switch
        {
            "Offline" => "power-off",
            "Online" => "power",
            "UnderMaintenance" => "wrench",
            "Error" => "exclamation-triangle",
            "Starting" => "play-circle",
            "ShuttingDown" => "stop-circle",
            "Idle" => "pause-circle",
            "Producing" => "cogs",
            _ => "question-circle"
        };
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
        yield return Code;
    }

    public override string ToString() => Name;

    /// <summary>
    /// Implicit conversion to string.
    /// </summary>
    public static implicit operator string(MachineStatus status) => status?.Name ?? string.Empty;

    /// <summary>
    /// Gets all available statuses.
    /// </summary>
    public static IEnumerable<MachineStatus> GetAll() => _statuses.Values;
}
