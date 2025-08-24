using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Machines.Queries;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Common.Interfaces;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Core;
using Microsoft.EntityFrameworkCore;

namespace NexusCore.Application.Machines.Handlers;

/// <summary>
/// Handler for retrieving comprehensive heating system data from machines.
/// </summary>
public sealed class GetMachineHeatingDataQueryHandler 
    : IRequestHandler<GetMachineHeatingDataQuery, Result<MachineHeatingDataResponse>>
{
    private readonly ILogger<GetMachineHeatingDataQueryHandler> _logger;
    private readonly IApplicationDbContext _dbContext;
    public GetMachineHeatingDataQueryHandler(
        ILogger<GetMachineHeatingDataQueryHandler> logger,
        IApplicationDbContext dbContext)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Result<MachineHeatingDataResponse>> Handle(
        GetMachineHeatingDataQuery request, 
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Retrieving heating data for machine {MachineId} requested by {RequestedBy}",
                request.MachineId, request.RequestedBy);

            // Validate machine exists and is active
            var machine = await _dbContext.Machines
                .Include(m => m.Branch)
                .FirstOrDefaultAsync(m => m.Id == request.MachineId, cancellationToken);

            if (machine == null)
            {
                _logger.LogWarning("Machine {MachineId} not found", request.MachineId);
                return Result<MachineHeatingDataResponse>.Error("Machine not found");
            }

            if (!machine.IsActive)
            {
                _logger.LogWarning("Machine {MachineId} is not active", request.MachineId);
                return Result<MachineHeatingDataResponse>.Error("Machine is not active");
            }

            var response = new MachineHeatingDataResponse
            {
                MachineId = machine.Id,
                MachineSerialNumber = machine.SerialNumber,
                RequestedBy = request.RequestedBy,
                RetrievedAt = DateTime.UtcNow
            };

            // Get current heating system status
            response.CurrentStatus = await GetCurrentHeatingStatus(machine, cancellationToken);

            // Get current temperature readings
            response.CurrentTemperatures = await GetCurrentTemperatureReadings(machine, cancellationToken);

            // Get heating element status
            response.HeatingElements = GetHeatingElementStatus(machine);

            // Calculate temperature comparisons
            response.TemperatureComparisons = GetTemperatureComparisons(machine);

            // Get historical data if requested
            if (request.IncludeHistoricalData)
            {
                response.HistoricalData = await GetHistoricalHeatingData(
                    machine, request.HistoricalDataHours, cancellationToken);
            }

            // Get current alerts
            response.Alerts = await GetHeatingAlerts(machine, cancellationToken);

            response.Success = true;

            _logger.LogInformation("Successfully retrieved heating data for machine {MachineSerialNumber}: " +
                "{TemperatureCount} temperatures, {ElementCount} elements, {AlertCount} alerts",
                machine.SerialNumber, response.CurrentTemperatures.Count, 
                response.HeatingElements.Count, response.Alerts.Count);

            return Result<MachineHeatingDataResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving heating data for machine {MachineId}", request.MachineId);
            return Result<MachineHeatingDataResponse>.Error($"Failed to retrieve heating data: {ex.Message}");
        }
    }

    private async Task<HeatingSystemStatus> GetCurrentHeatingStatus(Machine machine, CancellationToken cancellationToken)
    {
        // Get heating-related sensors for this machine
        var heatingSensors = await _dbContext.MachineSensors
            .Include(ms => ms.Sensor)
            .Where(ms => ms.MachineRef == machine.Id &&
                        ms.IsActive &&
                        (ms.Sensor.SensorType == SensorTypeEnum.TankBottomTemp ||
                         ms.Sensor.SensorType == SensorTypeEnum.TankWallTemp ||
                         ms.Sensor.SensorType == SensorTypeEnum.PumpTemp ||
                         ms.Sensor.SensorType == SensorTypeEnum.FountainTemp))
            .ToListAsync(cancellationToken);

        // Calculate system status based on sensor readings and machine state
        var status = machine.Status.Name switch
        {
            "Producing" => "Active",
            "Idle" => "Inactive", 
            "Error" => "Error",
            "UnderMaintenance" => "Maintenance",
            _ => "Unknown"
        };

        // Get latest power consumption (mock data for now)
        var powerConsumption = GetLatestPowerConsumption(machine);
        
        return new HeatingSystemStatus
        {
            Status = status,
            IsEnabled = machine.Status.Name == "Producing",
            PowerConsumption = powerConsumption,
            Efficiency = CalculateHeatingEfficiency(heatingSensors),
            LastMaintenanceDate = machine.LastMaintenanceDate,
            NextMaintenanceDate = machine.NextMaintenanceDate
        };
    }

    private async Task<List<TemperatureReading>> GetCurrentTemperatureReadings(Machine machine, CancellationToken cancellationToken)
    {
        var temperatureSensors = await _dbContext.MachineSensors
            .Include(ms => ms.Sensor)
            .Include(ms => ms.Readings)
            .Where(ms => ms.MachineRef == machine.Id &&
                        ms.IsActive &&
                        (ms.Sensor.SensorType == SensorTypeEnum.TankBottomTemp ||
                         ms.Sensor.SensorType == SensorTypeEnum.TankWallTemp ||
                         ms.Sensor.SensorType == SensorTypeEnum.PumpTemp ||
                         ms.Sensor.SensorType == SensorTypeEnum.FountainTemp))
            .ToListAsync(cancellationToken);

        var readings = new List<TemperatureReading>();

        foreach (var sensor in temperatureSensors)
        {
            var latestReading = sensor.Readings
                .OrderByDescending(r => r.Timestamp)
                .FirstOrDefault();

            if (latestReading != null)
            {
                readings.Add(new TemperatureReading
                {
                    SensorId = sensor.Sensor.Id.ToString(),
                    SensorName = sensor.Sensor.Name,
                    Temperature = latestReading.Value,
                    Unit = "C",
                    Timestamp = latestReading.Timestamp,
                    Quality = latestReading.Quality.ToString(),
                    Location = GetSensorLocation(sensor.Sensor.SensorType.ToString())
                });
            }
        }

        return readings;
    }

    private List<HeatingElementStatus> GetHeatingElementStatus(Machine machine)
    {
        // For now, return mock heating element data
        // In a real implementation, this would query actual heating element sensors
        var elements = new List<HeatingElementStatus>();

        // Mock heating elements based on machine type
        var elementNames = new[] { "Primary Heater", "Secondary Heater", "Auxiliary Heater" };
        
        foreach (var (name, index) in elementNames.Select((name, i) => (name, i)))
        {
            elements.Add(new HeatingElementStatus
            {
                ElementId = $"HEAT_{index + 1}",
                ElementName = name,
                IsActive = machine.Status.Name == "Producing",
                PowerOutput = machine.Status.Name == "Producing" ? 75.0m + (index * 5) : 0m,
                Temperature = machine.Status.Name == "Producing" ? 180.0m + (index * 10) : 25.0m,
                MaxTemperature = 250.0m,
                CurrentDraw = machine.Status.Name == "Producing" ? 12.5m + (index * 2) : 0m,
                Status = machine.Status.Name == "Error" ? "Error" : "Normal",
                LastUpdated = DateTime.UtcNow
            });
        }

        return elements;
    }

    private List<TemperatureComparison> GetTemperatureComparisons(Machine machine)
    {
        var comparisons = new List<TemperatureComparison>();

        // Get current recipe if machine is producing
        if (machine.Status.Name == "Producing" && machine.CurrentRecipe != null)
        {
            // Mock temperature comparisons based on recipe parameters
            var zones = new[] { "Tank Bottom", "Tank Wall", "Pump", "Fountain" };
            var targetTemps = new[] { 185.0m, 180.0m, 175.0m, 170.0m };
            var actualTemps = new[] { 183.5m, 182.1m, 176.8m, 168.9m };

            for (int i = 0; i < zones.Length; i++)
            {
                var variance = actualTemps[i] - targetTemps[i];
                var variancePercentage = Math.Abs(variance) / targetTemps[i] * 100;
                var acceptableVariance = 5.0m; // ±5°C

                comparisons.Add(new TemperatureComparison
                {
                    Zone = zones[i],
                    TargetTemperature = targetTemps[i],
                    ActualTemperature = actualTemps[i],
                    Variance = variance,
                    VariancePercentage = variancePercentage,
                    IsWithinRange = Math.Abs(variance) <= acceptableVariance,
                    AcceptableVariance = acceptableVariance
                });
            }
        }

        return comparisons;
    }

    private async Task<List<HistoricalHeatingData>> GetHistoricalHeatingData(Machine machine, int hours, CancellationToken cancellationToken)
    {
        var historicalData = new List<HistoricalHeatingData>();
        var startTime = DateTime.UtcNow.AddHours(-hours);

        // Get historical sensor readings
        var readings = await _dbContext.SensorReadings
            .Include(sr => sr.Sensor)
            .Where(sr => sr.Sensor.Machine.Any(ms => ms.MachineRef == machine.Id) &&
                        sr.Timestamp >= startTime &&
                        (sr.Sensor.SensorType == SensorTypeEnum.TankBottomTemp ||
                         sr.Sensor.SensorType == SensorTypeEnum.TankWallTemp ||
                         sr.Sensor.SensorType == SensorTypeEnum.PumpTemp ||
                         sr.Sensor.SensorType == SensorTypeEnum.FountainTemp))
            .OrderBy(sr => sr.Timestamp)
            .ToListAsync(cancellationToken);

        // Group readings by hour and create data points
        var groupedReadings = readings
            .GroupBy(r => new DateTime(r.Timestamp.Year, r.Timestamp.Month, r.Timestamp.Day, r.Timestamp.Hour, 0, 0))
            .OrderBy(g => g.Key);

        foreach (var group in groupedReadings)
        {
            var temperatures = new Dictionary<string, decimal>();
            
            foreach (var reading in group)
            {
                var sensorName = reading.Sensor.Name;
                if (!temperatures.ContainsKey(sensorName))
                {
                    temperatures[sensorName] = reading.Value;
                }
            }

            historicalData.Add(new HistoricalHeatingData
            {
                Timestamp = group.Key,
                Temperatures = temperatures,
                PowerConsumption = 2200.0m, // Mock data
                Efficiency = 85.5m // Mock data
            });
        }

        return historicalData;
    }

    private async Task<List<HeatingAlert>> GetHeatingAlerts(Machine machine, CancellationToken cancellationToken)
    {
        var alerts = new List<HeatingAlert>();

        // Get recent error logs related to heating
        var recentLogs = await _dbContext.MachineOperationLogs
            .Where(log => log.MachineRef == machine.Id &&
                         log.LogTime >= DateTime.UtcNow.AddHours(-24) &&
                         (log.Description.Contains("temperature") ||
                          log.Description.Contains("heating") ||
                          log.Description.Contains("thermal")))
            .OrderByDescending(log => log.LogTime)
            .ToListAsync(cancellationToken);

        foreach (var log in recentLogs)
        {
            alerts.Add(new HeatingAlert
            {
                AlertId = log.Id.ToString(),
                AlertType = "Temperature",
                Severity = log.Severity.ToString(),
                Message = log.Description,
                TriggeredAt = log.LogTime,
                IsActive = !log.IsAcknowledged,
                RelatedComponent = ExtractComponentFromMessage(log.Description)
            });
        }

        return alerts;
    }

    private decimal GetLatestPowerConsumption(Machine machine)
    {
        // Mock implementation - in real scenario, this would query power sensors
        return machine.Status.Name == "Producing" ? 2200.0m : 150.0m;
    }

    private decimal CalculateHeatingEfficiency(List<MachineSensor> heatingSensors)
    {
        // Mock efficiency calculation
        return heatingSensors.Any() ? 85.5m : 0m;
    }

    private string GetSensorLocation(string sensorTypeName)
    {
        return sensorTypeName switch
        {
            var name when name.Contains("Bottom") => "Tank Bottom",
            var name when name.Contains("Wall") => "Tank Wall", 
            var name when name.Contains("Pump") => "Pump Area",
            var name when name.Contains("Fountain") => "Fountain Area",
            _ => "Unknown"
        };
    }

    private string? ExtractComponentFromMessage(string message)
    {
        if (message.Contains("pump")) return "Pump";
        if (message.Contains("tank")) return "Tank";
        if (message.Contains("heater")) return "Heater";
        if (message.Contains("sensor")) return "Sensor";
        return null;
    }
}
