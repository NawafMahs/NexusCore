using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NexusCore.Core.SharedKernel;
using NexusCore.Dashboard.API.Models;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Machines.ValueObjects;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Infrastructure.Data;
using NexusCore.Utilities;

namespace NexusCore.Dashboard.API.Services
{
    /// <summary>
    /// Implementation of IMachineTelemetryService for processing machine telemetry data
    /// </summary>
    public class MachineTelemetryService : IMachineTelemetryService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<MachineTelemetryService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineTelemetryService"/> class
        /// </summary>
        /// <param name="dbContext">Database context</param>
        /// <param name="logger">Logger</param>
        public MachineTelemetryService(ApplicationDbContext dbContext, ILogger<MachineTelemetryService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Processes and stores telemetry data from a machine
        /// </summary>
        /// <param name="telemetry">The telemetry data to process</param>
        /// <returns>Response with processing result</returns>
        public async Task<Result<MachineTelemetryResponseDto>> ProcessTelemetryAsync(MachineTelemetryDto telemetry)
        {
            try
            {
                if (telemetry == null)
                {
                    return Result<MachineTelemetryResponseDto>.Error("Telemetry data cannot be null");
                }

                if (string.IsNullOrEmpty(telemetry.MachineId))
                {
                    return Result<MachineTelemetryResponseDto>.Error("Machine ID is required");
                }

                // Try to find the machine by serial number (assuming MachineId is the serial number)
                var machine = await _dbContext.Machines
                    .FirstOrDefaultAsync(m => m.SerialNumber == telemetry.MachineId);
                
                if (machine == null)
                {
                    return Result<MachineTelemetryResponseDto>.NotFound($"Machine with serial number {telemetry.MachineId} not found");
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
                                catch (Exception ex)
                                {
                                    _logger.LogWarning(ex, "Failed to complete startup for machine {MachineId}", telemetry.MachineId);
                                }
                            }
                        }
                        break;
                    case "ERROR":
                        if (machine.Status.Name != "Error")
                        {
                            machine.ReportError("Machine reported error status via telemetry", "TELEMETRY_ERROR", "Telemetry System");
                        }
                        break;
                    case "OFFLINE":
                        if (machine.Status.Name != "Offline")
                        {
                            machine.TakeOffline("Telemetry System", "Machine reported offline status via telemetry");
                        }
                        break;
                }

                // Process sensor readings if available
                if (telemetry.SensorReadings != null && telemetry.SensorReadings.Any())
                {
                    await ProcessSensorReadingsAsync(machine, telemetry);
                }

                // Save changes
                await _dbContext.SaveChangesAsync();

                var response = new MachineTelemetryResponseDto
                {
                    Success = true,
                    Message = "Telemetry processed successfully",
                    TelemetryId = Guid.NewGuid() // In a real implementation, this would be the actual stored record ID
                };

                return Result<MachineTelemetryResponseDto>.Success(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing telemetry for machine {MachineId}", telemetry?.MachineId);
                return Result<MachineTelemetryResponseDto>.Error($"Failed to process telemetry: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves recent telemetry data for a specific machine
        /// </summary>
        /// <param name="machineId">ID of the machine</param>
        /// <param name="limit">Maximum number of records to return</param>
        /// <returns>List of telemetry records</returns>
        public async Task<Result<IEnumerable<MachineTelemetryDto>>> GetRecentTelemetryAsync(string machineId, int limit = 100)
        {
            try
            {
                if (string.IsNullOrEmpty(machineId))
                {
                    return Result<IEnumerable<MachineTelemetryDto>>.Error("Machine ID is required");
                }

                // Find the machine by serial number
                var machine = await _dbContext.Machines
                    .FirstOrDefaultAsync(m => m.SerialNumber == machineId);
                    
                if (machine == null)
                {
                    return Result<IEnumerable<MachineTelemetryDto>>.NotFound($"Machine with serial number {machineId} not found");
                }
                
                // Get machine sensors
                var machineSensors = await _dbContext.MachineSensors
                    .Where(ms => ms.MachineRef == machine.Id)
                    .ToListAsync();
                    
                if (!machineSensors.Any())
                {
                    return Result<IEnumerable<MachineTelemetryDto>>.Success(Enumerable.Empty<MachineTelemetryDto>());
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
                
                return Result<IEnumerable<MachineTelemetryDto>>.Success(telemetryList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recent telemetry for machine {MachineId}", machineId);
                return Result<IEnumerable<MachineTelemetryDto>>.Error($"Failed to retrieve telemetry: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the latest telemetry record for a specific machine
        /// </summary>
        /// <param name="machineId">ID of the machine</param>
        /// <returns>Latest telemetry record or null if none exists</returns>
        public async Task<Result<MachineTelemetryDto?>> GetLatestTelemetryAsync(string machineId)
        {
            try
            {
                if (string.IsNullOrEmpty(machineId))
                {
                    return Result<MachineTelemetryDto?>.Error("Machine ID is required");
                }

                // Find the machine by serial number
                var machine = await _dbContext.Machines
                    .FirstOrDefaultAsync(m => m.SerialNumber == machineId);
                    
                if (machine == null)
                {
                    return Result<MachineTelemetryDto?>.NotFound($"Machine with serial number {machineId} not found");
                }
                
                // Get machine sensors
                var machineSensors = await _dbContext.MachineSensors
                    .Where(ms => ms.MachineRef == machine.Id)
                    .ToListAsync();
                    
                if (!machineSensors.Any())
                {
                    var emptyTelemetry = new MachineTelemetryDto
                    {
                        MessageId = Guid.NewGuid().ToString(),
                        MachineId = machineId,
                        Timestamp = DateTime.UtcNow,
                        Status = machine.Status.Name,
                        SensorReadings = new Dictionary<string, double>()
                    };
                    return Result<MachineTelemetryDto?>.Success(emptyTelemetry);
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
                    var emptyTelemetry = new MachineTelemetryDto
                    {
                        MessageId = Guid.NewGuid().ToString(),
                        MachineId = machineId,
                        Timestamp = DateTime.UtcNow,
                        Status = machine.Status.Name,
                        SensorReadings = new Dictionary<string, double>()
                    };
                    return Result<MachineTelemetryDto?>.Success(emptyTelemetry);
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
                
                return Result<MachineTelemetryDto?>.Success(telemetry);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving latest telemetry for machine {MachineId}", machineId);
                return Result<MachineTelemetryDto?>.Error($"Failed to retrieve latest telemetry: {ex.Message}");
            }
        }

        /// <summary>
        /// Processes sensor readings from telemetry data
        /// </summary>
        /// <param name="machine">The machine entity</param>
        /// <param name="telemetry">The telemetry data containing sensor readings</param>
        private async Task ProcessSensorReadingsAsync(Machine machine, MachineTelemetryDto telemetry)
        {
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
                    _logger.LogWarning("Sensor {SensorName} not found on machine {MachineId}", sensorName, telemetry.MachineId);
                }
            }
        }
    }
}