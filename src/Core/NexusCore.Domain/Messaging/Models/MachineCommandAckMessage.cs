namespace NexusCore.Domain.Messaging.Models;

/// <summary>
/// Represents an acknowledgment from a machine for a received command.
/// </summary>
public class MachineCommandAckMessage : MachineMessage
{
    /// <summary>
    /// Gets or sets the original command message ID.
    /// </summary>
    public required string CommandMessageId { get; set; }

    /// <summary>
    /// Gets or sets whether the command was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets any error message.
    /// </summary>
    public required string ErrorMessage { get; set; } = string.Empty;
}