namespace NexusCore.Domain.Messaging.Models;

/// <summary>
/// Represents a command sent to a machine.
/// </summary>
public class MachineCommandMessage : MachineMessage
{
    /// <summary>
    /// Gets or sets the command type.
    /// </summary>
    public required string CommandType { get; set; }

    /// <summary>
    /// Gets or sets the command parameters.
    /// </summary>
    public Dictionary<string, object> Parameters { get; set; } = new();

    /// <summary>
    /// Gets or sets the user who initiated the command.
    /// </summary>
    public required string InitiatedBy { get; set; }
}
