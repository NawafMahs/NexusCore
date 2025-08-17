using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NexusCore.Dashboard.API.Models;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Machines.ValueObjects;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Infrastructure.Data;

namespace NexusCore.Dashboard.API.Services
{
    /// <summary>
    /// Implementation of IMachineTelemetryService for processing machine telemetry data
    /// </summary>
    public class MachineTelemetryService : IMachineTelemetryService
    {
        private readonly NexusCoreDbContext _dbContext;
        private readonly ILogger<MachineTelemetryService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineTelemetryService"/> class
        /// </summary>
        /// <param name="dbContext">Database context</param>
        /// <param name="logger">Logger</param>
        public MachineTelemetryService(NexusCoreDbContext dbContext, ILogger<MachineTelemetryService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Processes and stores telemetry data from a machine
        /// </summary>
        /// <param name="telemetry">The telemetry data to process</param>
        /// <returns>Response with processing result</returns>
        public async Task<MachineTelemetryResponseDto> ProcessTelemetryAsync(MachineTelemetryDto telemetry)
        {
            try
            {
                if (telemetry == null)
                {
                    return new MachineTelemetryResponseDto
                    {
                        Success = false,
                        Message = "Telemetry data cannot be null"
                    };
                }

                if (string.IsNullOrEmpty(telemetry.MachineId))
                {
                    return new MachineTelemetryResponseDto
                    {
                        Success = false,
                        Message = "Machine ID is required"
                    };
                }

                // Try to find the machine by serial number (assuming MachineId is the serial number)
                var machine = await _dbContext.Machines
                    .FirstOrDefaultAsync(m => m.SerialNumber == telemetry.MachineId);
                
                if (machine == null)
                {
                    _logger.LogWarning("Machine with serial number {SerialNumber} not found", telemetry.MachineId);
                    
                    return new MachineTelemetryResponseDto
                    {
                        Success = false,
                        Message = $"Machine with serial number {telemetry.MachineId} not found"
                    };
                }

                // Update machine status based on telemetry
                var statusName = telemetry.Status.ToUpperInvariant();
                
                switch (statusName)
                {
                    case "RUNNING":
                        if (machine.Status.Name != "Producing")
                        {
                            machine.BringOnline("Telemetry System");
                            // Ideally we would start production, but we need a recipe and batch number
                        }
                        break;
                    case "IDLE":
                        if (machine.Status.Name != "Idle")
                        {
                            // If machine is producing, stop production
                            if (machine.Status.Name == "Producing")
                            {
                                machine.StopProduction("Telemetry System", "Machine reported idle status");
                            }
                            // Otherwise, try to transition to idle via startup completion
                            else if (machine.Status.Name == "Starting")
                            {
                                try {
                                    machine.CompleteStartup("Telemetry System");
                                }
                                catch (Exception ex) {
                                    _logger.LogWarning(ex, "Could not transition machine to idle state");
                                }
                            }
                        }
                        break;
                    case "WARNING":
                        // If there are error codes, log a warning
                        if (telemetry.ErrorCodes.Any())
                        {
                            // Log warning with the first error code
                            machine.ReportError(
                                $"Warning from machine telemetry: {telemetry.ErrorCodes.First()}", 
                                string.Join(",", telemetry.ErrorCodes),
                                "Telemetry System");
                        }
                        break;
                    case "ERROR":
                        // Transition to error state with error codes
                        if (telemetry.ErrorCodes.Any())
                        {
                            machine.ReportError(
                                $"Error from machine telemetry: {telemetry.ErrorCodes.First()}", 
                                string.Join(",", telemetry.ErrorCodes),
                                "Telemetry System");
                        }
                        else
                        {
                            machine.ReportError(
                                "Unknown error from machine telemetry", 
                                null,
                                "Telemetry System");
                        }
                        break;
                    case "OFFLINE":
                        machine.TakeOffline("Telemetry System", "Machine reported offline status");
                        break;
                    default:
                        // Unknown status, just log it
                        _logger.LogWarning("Unknown machine status: {Status}", statusName);
                        break;
                }

                // Process sensor readings
                foreach (var (sensorName, value) in telemetry.SensorReadings)
                {
                    // Find the sensor on the machine
                    var machineSensor = await _dbContext.MachineSensors
                        .Include(ms => ms.Sensor)
                        .FirstOrDefaultAsync(ms => ms.MachineRef == machine.Id && ms.Name == sensorName);
                    
                    if (machineSensor != null)
                    {
                        // Create a new sensor reading
                        var sensorReading = new SensorReading(machineSensor.Sensor, (decimal)value, telemetry.Timestamp);
                        _dbContext.SensorReadings.Add(sensorReading);
                    }
                    else
                    {
                        _logger.LogWarning(
                            "Sensor {SensorName} not found on machine {MachineId}", 
                            sensorName, 
                            telemetry.MachineId);
                    }
                }
                
                // Save changes to database
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation(
                    "Processed telemetry from machine {MachineId} with {SensorCount} sensor readings", 
                    telemetry.MachineId, 
                    telemetry.SensorReadings.Count);

                return new MachineTelemetryResponseDto
                {
                    Success = true,
                    Message = "Telemetry processed successfully",
                    TelemetryId = Guid.NewGuid() // Just a placeholder since we're not storing telemetry as a separate entity
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing telemetry from machine {MachineId}", telemetry?.MachineId);
                
                return new MachineTelemetryResponseDto
                {
                    Success = false,
                    Message = $"Error processing telemetry: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Retrieves recent telemetry data for a specific machine
        /// </summary>
        /// <param name="machineId">ID of the machine</param>
        /// <param name="limit">Maximum number of records to return</param>
        /// <returns>List of telemetry records</returns>
        public async Task<IEnumerable<MachineTelemetryDto>> GetRecentTelemetryAsync(string machineId, int limit = 100)
        {
            // Find the machine by serial number
            var machine = await _dbContext.Machines
                .FirstOrDefaultAsync(m => m.SerialNumber == machineId);
                
            if (machine == null)
            {
                return Enumerable.Empty<MachineTelemetryDto>();
            }
            
            // Get machine sensors
            var machineSensors = await _dbContext.MachineSensors
                .Where(ms => ms.MachineRef == machine.Id)
                .ToListAsync();
                
            if (!machineSensors.Any())
            {
                return Enumerable.Empty<MachineTelemetryDto>();
            }
            
            // Get sensor IDs
            var sensorIds = machineSensors.Select(ms => ms.SensorRef).ToList();
            
            // Get recent sensor readings for these sensors
            var readings = await _dbContext.SensorReadings
                .Include(sr => sr.Sensor)
                .Where(sr => sensorIds.Contains(sr.SensorRef))
                .OrderByDescending(sr => sr.Timestamp)
                .GroupBy(sr => sr.Timestamp)
                .Take(limit)
                .ToListAsync();
                
            // Group readings by timestamp to create telemetry DTOs
            var telemetryList = new List<MachineTelemetryDto>();
            
            foreach (var group in readings)
            {
                var telemetry = new MachineTelemetryDto
                {
                    MessageId = Guid.NewGuid().ToString(), // Generate a placeholder message ID
                    MachineId = machineId,
                    Timestamp = group.Key,
                    Status = machine.Status.Name,
                    SensorReadings = group.ToDictionary(r => r.Sensor.Name, r => (double)r.Value)
                };
                
                telemetryList.Add(telemetry);
            }
            
            return telemetryList;
        }

        /// <summary>
        /// Gets the latest telemetry record for a specific machine
        /// </summary>
        /// <param name="machineId">ID of the machine</param>
        /// <returns>Latest telemetry record or null if none exists</returns>
        public async Task<MachineTelemetryDto?> GetLatestTelemetryAsync(string machineId)
        {
            // Find the machine by serial number
            var machine = await _dbContext.Machines
                .FirstOrDefaultAsync(m => m.SerialNumber == machineId);
                
            if (machine == null)
            {
                return null;
            }
            
            // Get machine sensors
            var machineSensors = await _dbContext.MachineSensors
                .Where(ms => ms.MachineRef == machine.Id)
                .ToListAsync();
                
            if (!machineSensors.Any())
            {
                return new MachineTelemetryDto
                {
                    MessageId = Guid.NewGuid().ToString(),
                    MachineId = machineId,
                    Timestamp = DateTime.UtcNow,
                    Status = machine.Status.Name,
                    SensorReadings = new Dictionary<string, double>()
                };
            }
            
            // Get sensor IDs
            var sensorIds = machineSensors.Select(ms => ms.SensorRef).ToList();
            
            // Get the latest timestamp for any sensor reading for this machine
            var latestTimestamp = await _dbContext.SensorReadings
                .Where(sr => sensorIds.Contains(sr.SensorRef))
                .OrderByDescending(sr => sr.Timestamp)
                .Select(sr => sr.Timestamp)
                .FirstOrDefaultAsync();
                
            if (latestTimestamp == default)
            {
                return new MachineTelemetryDto
                {
                    MessageId = Guid.NewGuid().ToString(),
                    MachineId = machineId,
                    Timestamp = DateTime.UtcNow,
                    Status = machine.Status.Name,
                    SensorReadings = new Dictionary<string, double>()
                };
            }
            
            // Get all readings at this timestamp
            var latestReadings = await _dbContext.SensorReadings
                .Include(sr => sr.Sensor)
                .Where(sr => sensorIds.Contains(sr.SensorRef) && sr.Timestamp == latestTimestamp)
                .ToListAsync();
                
            // Create telemetry DTO
            var telemetry = new MachineTelemetryDto
            {
                MessageId = Guid.NewGuid().ToString(), // Generate a placeholder message ID
                MachineId = machineId,
                Timestamp = latestTimestamp,
                Status = machine.Status.Name,
                SensorReadings = latestReadings.ToDictionary(r => r.Sensor.Name, r => (double)r.Value)
            };
            
            return telemetry;
        }
    }
}