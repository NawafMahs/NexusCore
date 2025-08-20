namespace NexusCore.Domain.Messaging.Models;

/// <summary>
/// Base class for machine communication messages.
/// </summary>
public abstract class MachineMessage
{
    /// <summary>
    /// Gets or sets the unique identifier for this message.
    /// </summary>
    public string MessageId { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Gets or sets the timestamp when the message was created.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the machine identifier.
    /// </summary>
    public required string MachineId { get; set; }
}