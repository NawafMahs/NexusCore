namespace NexusCore.Domain.Messaging.Models;

/// <summary>
/// Represents telemetry data received from a machine.
/// </summary>
public class MachineTelemetryMessage : MachineMessage
{
    /// <summary>
    /// Gets or sets the sensor readings.
    /// </summary>
    public Dictionary<string, decimal> SensorReadings { get; set; } = new();

    /// <summary>
    /// Gets or sets the machine status.
    /// </summary>
    public required string Status { get; set; }

    /// <summary>
    /// Gets or sets any error/warning codes.
    /// </summary>
    public List<string> ErrorCodes { get; set; } = new();
}