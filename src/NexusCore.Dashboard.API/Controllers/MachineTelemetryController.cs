using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NexusCore.Dashboard.API.Models;
using NexusCore.Dashboard.API.Services;

namespace NexusCore.Dashboard.API.Controllers
{
    /// <summary>
    /// Controller for handling machine telemetry data
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class MachineTelemetryController : ControllerBase
    {
        private readonly IMachineTelemetryService _telemetryService;
        private readonly ILogger<MachineTelemetryController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineTelemetryController"/> class
        /// </summary>
        /// <param name="telemetryService">The telemetry service</param>
        /// <param name="logger">The logger</param>
        public MachineTelemetryController(
            IMachineTelemetryService telemetryService,
            ILogger<MachineTelemetryController> logger)
        {
            _telemetryService = telemetryService ?? throw new ArgumentNullException(nameof(telemetryService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Receives telemetry data from machines
        /// </summary>
        /// <param name="telemetry">The telemetry data</param>
        /// <returns>Processing result</returns>
        [HttpPost]
        [ProducesResponseType(typeof(MachineTelemetryResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReceiveTelemetry([FromBody] MachineTelemetryDto telemetry)
        {
            if (telemetry == null)
            {
                return BadRequest("Telemetry data cannot be null");
            }

            try
            {
                _logger.LogInformation(
                    "Received telemetry from machine {MachineId} with {SensorCount} sensor readings",
                    telemetry.MachineId,
                    telemetry.SensorReadings.Count);

                var result = await _telemetryService.ProcessTelemetryAsync(telemetry);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing telemetry from machine {MachineId}", telemetry.MachineId);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new MachineTelemetryResponseDto
                    {
                        Success = false,
                        Message = $"An error occurred: {ex.Message}"
                    });
            }
        }

        /// <summary>
        /// Gets the latest telemetry for a specific machine
        /// </summary>
        /// <param name="machineId">The machine ID (serial number)</param>
        /// <returns>Latest telemetry data</returns>
        [HttpGet("{machineId}/latest")]
        [ProducesResponseType(typeof(MachineTelemetryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLatestTelemetry(string machineId)
        {
            var telemetry = await _telemetryService.GetLatestTelemetryAsync(machineId);
            
            if (telemetry == null)
            {
                return NotFound($"No telemetry found for machine {machineId}");
            }
            
            return Ok(telemetry);
        }

        /// <summary>
        /// Gets recent telemetry for a specific machine
        /// </summary>
        /// <param name="machineId">The machine ID (serial number)</param>
        /// <param name="limit">Maximum number of records to return (default: 100)</param>
        /// <returns>List of telemetry records</returns>
        [HttpGet("{machineId}")]
        [ProducesResponseType(typeof(IEnumerable<MachineTelemetryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRecentTelemetry(string machineId, [FromQuery] int limit = 100)
        {
            var telemetry = await _telemetryService.GetRecentTelemetryAsync(machineId, limit);
            return Ok(telemetry);
        }
    }
}





