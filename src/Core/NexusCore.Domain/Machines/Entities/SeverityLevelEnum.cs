namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents severity levels for machine events and log entries.
/// </summary>
public enum SeverityLevelEnum
{
    /// <summary>
    /// Trace-level information for detailed debugging
    /// </summary>
    Trace = 0,
    
    /// <summary>
    /// Informational messages that highlight normal application flow
    /// </summary>
    Info = 1,
    
    /// <summary>
    /// Warning messages that indicate potential issues
    /// </summary>
    Warning = 2,
    
    /// <summary>
    /// Error messages that indicate failures that should be investigated
    /// </summary>
    Error = 3,
    
    /// <summary>
    /// Critical errors that require immediate attention
    /// </summary>
    Critical = 4
}
