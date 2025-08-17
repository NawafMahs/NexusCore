using System;
using System.Collections.Generic;

namespace NexusCore.Dashboard.API.Models
{
    /// <summary>
    /// Data transfer object for machine telemetry data received from machines
    /// </summary>
    public class MachineTelemetryDto
    {
        /// <summary>
        /// Unique identifier for the telemetry message
        /// </summary>
        public string MessageId { get; set; } = Guid.NewGuid().ToString();
        
        /// <summary>
        /// Timestamp when the telemetry was collected
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Identifier of the machine sending the telemetry
        /// </summary>
        public string MachineId { get; set; } = string.Empty;
        
        /// <summary>
        /// Dictionary of sensor readings with sensor name as key and reading value as value
        /// </summary>
        public Dictionary<string, double> SensorReadings { get; set; } = new();
        
        /// <summary>
        /// Current status of the machine (e.g., "RUNNING", "WARNING", "ERROR", "OFFLINE")
        /// </summary>
        public string Status { get; set; } = string.Empty;
        
        /// <summary>
        /// List of error codes if the machine is in an error state
        /// </summary>
        public List<string> ErrorCodes { get; set; } = new();
    }

    /// <summary>
    /// Response returned after processing machine telemetry
    /// </summary>
    public class MachineTelemetryResponseDto
    {
        /// <summary>
        /// Whether the telemetry was successfully processed
        /// </summary>
        public bool Success { get; set; }
        
        /// <summary>
        /// Message describing the result
        /// </summary>
        public string Message { get; set; } = string.Empty;
        
        /// <summary>
        /// Timestamp when the telemetry was processed
        /// </summary>
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Optional ID for the stored telemetry record
        /// </summary>
        public Guid? TelemetryId { get; set; }
    }
}