namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents types of sensors that can be attached to machines.
/// </summary>
public enum SensorTypeEnum
{
    /// <summary>
    /// Temperature sensors
    /// </summary>
    Temperature = 0,
    
    /// <summary>
    /// Pressure sensors
    /// </summary>
    Pressure = 1,
    
    /// <summary>
    /// Flow rate sensors
    /// </summary>
    Flow = 2,
    
    /// <summary>
    /// Level sensors
    /// </summary>
    Level = 3,
    
    /// <summary>
    /// Proximity sensors
    /// </summary>
    Proximity = 4,
    
    /// <summary>
    /// Position sensors
    /// </summary>
    Position = 5,
    
    /// <summary>
    /// Vibration sensors
    /// </summary>
    Vibration = 6,
    
    /// <summary>
    /// pH sensors
    /// </summary>
    PH = 7,
    
    /// <summary>
    /// Conductivity sensors
    /// </summary>
    Conductivity = 8,
    
    /// <summary>
    /// Weight/load sensors
    /// </summary>
    Weight = 9,
    
    /// <summary>
    /// Humidity sensors
    /// </summary>
    Humidity = 10,
    
    /// <summary>
    /// Other sensor types
    /// </summary>
    Other = 99
}
