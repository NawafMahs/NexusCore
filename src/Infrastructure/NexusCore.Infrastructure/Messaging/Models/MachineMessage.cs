using System;
using System.Collections.Generic;

namespace NexusCore.Infrastructure.Messaging.Models
{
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
}