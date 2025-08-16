namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents types of events that can occur on a machine.
/// </summary>
public enum EventTypeEnum
{
    /// <summary>
    /// Informational events
    /// </summary>
    SystemInfo = 0,
    
    /// <summary>
    /// System warning events
    /// </summary>
    SystemWarning = 1,
    
    /// <summary>
    /// System error events
    /// </summary>
    SystemError = 2,
    
    /// <summary>
    /// Machine state change events
    /// </summary>
    StateChange = 3,
    
    /// <summary>
    /// User action events
    /// </summary>
    UserAction = 4,
    
    /// <summary>
    /// Machine start events
    /// </summary>
    MachineStart = 5,
    
    /// <summary>
    /// Machine stop events
    /// </summary>
    MachineStop = 6,
    
    /// <summary>
    /// Production batch start events
    /// </summary>
    BatchStart = 7,
    
    /// <summary>
    /// Production batch complete events
    /// </summary>
    BatchComplete = 8,
    
    /// <summary>
    /// Production complete events
    /// </summary>
    ProductionComplete = 9,
    
    /// <summary>
    /// Maintenance start events
    /// </summary>
    MaintenanceStart = 10,
    
    /// <summary>
    /// Maintenance complete events
    /// </summary>
    MaintenanceComplete = 11,
    
    /// <summary>
    /// Calibration events
    /// </summary>
    Calibration = 12,
    
    /// <summary>
    /// Sensor events
    /// </summary>
    SensorEvent = 13,
    
    /// <summary>
    /// Recipe change events
    /// </summary>
    RecipeChange = 14,
    
    /// <summary>
    /// Configuration change events
    /// </summary>
    ConfigurationChange = 15,
    
    /// <summary>
    /// Setting change events
    /// </summary>
    SettingChange = 16
}