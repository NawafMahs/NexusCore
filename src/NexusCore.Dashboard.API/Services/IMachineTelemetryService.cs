using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NexusCore.Core.SharedKernel;
using NexusCore.Dashboard.API.Models;

namespace NexusCore.Dashboard.API.Services
{
    /// <summary>
    /// Interface for machine telemetry processing service
    /// </summary>
    public interface IMachineTelemetryService
    {
        /// <summary>
        /// Processes and stores telemetry data from a machine
        /// </summary>
        /// <param name="telemetry">The telemetry data to process</param>
        /// <returns>Response with processing result</returns>
        Task<Result<MachineTelemetryResponseDto>> ProcessTelemetryAsync(MachineTelemetryDto telemetry);

        /// <summary>
        /// Retrieves recent telemetry data for a specific machine
        /// </summary>
        /// <param name="machineId">ID of the machine</param>
        /// <param name="limit">Maximum number of records to return</param>
        /// <returns>List of telemetry records</returns>
        Task<Result<IEnumerable<MachineTelemetryDto>>> GetRecentTelemetryAsync(string machineId, int limit = 100);

        /// <summary>
        /// Gets the latest telemetry record for a specific machine
        /// </summary>
        /// <param name="machineId">ID of the machine</param>
        /// <returns>Latest telemetry record or null if none exists</returns>
        Task<Result<MachineTelemetryDto?>> GetLatestTelemetryAsync(string machineId);
    }
}