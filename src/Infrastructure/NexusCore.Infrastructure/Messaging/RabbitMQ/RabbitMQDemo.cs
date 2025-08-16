using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NexusCore.Infrastructure.Messaging.Models;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ
{
    /// <summary>
    /// Demo class to demonstrate RabbitMQ machine messaging.
    /// </summary>
    public class RabbitMQDemo
    {
        private readonly MachineMessagingService _machineMessagingService;
        private readonly ILogger<RabbitMQDemo> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="RabbitMQDemo"/> class.
        /// </summary>
        /// <param name="machineMessagingService">The machine messaging service.</param>
        /// <param name="logger">The logger.</param>
        public RabbitMQDemo(
            MachineMessagingService machineMessagingService,
            ILogger<RabbitMQDemo> logger)
        {
            _machineMessagingService = machineMessagingService ?? throw new ArgumentNullException(nameof(machineMessagingService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            
            // Subscribe to telemetry events
            _machineMessagingService.TelemetryReceived += OnTelemetryReceived;
        }

        /// <summary>
        /// Runs the RabbitMQ demo.
        /// </summary>
        public async Task RunDemoAsync()
        {
            try
            {
                // Initialize the service
                await _machineMessagingService.InitializeAsync();
                _logger.LogInformation("RabbitMQ Demo initialized");
                
                // Machine ID for the demo
                var machineId = "machine-001";
                
                // Simulate sending a command
                _logger.LogInformation("Sending START command to machine {MachineId}", machineId);
                var commandId = Guid.NewGuid().ToString();
                
                await _machineMessagingService.SendCommandAsync(
                    machineId,
                    "START",
                    new Dictionary<string, object>
                    {
                        { "speed", 100 },
                        { "mode", "automatic" }
                    },
                    "admin@nexuscore.com",
                    (ack) =>
                    {
                        _logger.LogInformation(
                            "Received acknowledgment for START command: Success={Success}, Error={ErrorMessage}",
                            ack.Success,
                            ack.ErrorMessage);
                        return Task.CompletedTask;
                    });
                
                // Wait a moment
                await Task.Delay(1000);
                
                // Simulate sending telemetry
                _logger.LogInformation("Publishing telemetry from machine {MachineId}", machineId);
                await _machineMessagingService.PublishTelemetryAsync(
                    machineId,
                    "RUNNING",
                    new Dictionary<string, decimal>
                    {
                        { "temperature", 45.5m },
                        { "pressure", 72.3m },
                        { "speed", 98.7m },
                        { "power", 2200.0m }
                    });
                
                // Wait a moment
                await Task.Delay(1000);
                
                // Simulate sending an acknowledgment
                _logger.LogInformation("Publishing command acknowledgment from machine {MachineId}", machineId);
                await _machineMessagingService.PublishCommandAckAsync(
                    machineId,
                    commandId,
                    true);
                    
                // Keep the demo running for a while to observe messages
                _logger.LogInformation("Demo running. Press Ctrl+C to exit.");
                await Task.Delay(TimeSpan.FromMinutes(5));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in RabbitMQ Demo");
            }
        }

        private void OnTelemetryReceived(object? sender, MachineTelemetryMessage telemetry)
        {
            _logger.LogInformation(
                "Received telemetry: Machine={MachineId}, Status={Status}, Sensors={SensorCount}",
                telemetry.MachineId,
                telemetry.Status,
                telemetry.SensorReadings.Count);
                
            // Log the sensor readings
            foreach (var (sensor, value) in telemetry.SensorReadings)
            {
                _logger.LogInformation("  {Sensor}: {Value}", sensor, value);
            }
        }

        /// <summary>
        /// Creates a demo instance from a service provider.
        /// </summary>
        /// <param name="serviceProvider">The service provider.</param>
        /// <returns>The demo instance.</returns>
        public static RabbitMQDemo CreateFromServiceProvider(IServiceProvider serviceProvider)
        {
            var machineMessagingService = serviceProvider.GetRequiredService<MachineMessagingService>();
            var logger = serviceProvider.GetRequiredService<ILogger<RabbitMQDemo>>();
            
            return new RabbitMQDemo(machineMessagingService, logger);
        }
    }
}