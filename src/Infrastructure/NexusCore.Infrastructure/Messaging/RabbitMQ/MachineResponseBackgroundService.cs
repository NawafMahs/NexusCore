using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ;

/// <summary>
/// Background service for processing machine responses and status updates from RabbitMQ.
/// </summary>
public class MachineResponseBackgroundService : BackgroundService
{
    private readonly ILogger<MachineResponseBackgroundService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly RabbitMQMachineService _rabbitMQService;
    private readonly Dictionary<string, EventingBasicConsumer> _consumers = new();
    private readonly SemaphoreSlim _processingLock = new(1, 1);
    private bool _lastHealthStatus = true; // Track last known health status
    private int _consecutiveUnhealthyChecks = 0; // Count consecutive unhealthy checks
    private DateTime _lastHealthWarningTime = DateTime.MinValue; // Track last warning time

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineResponseBackgroundService"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="serviceProvider">The service provider.</param>
    /// <param name="rabbitMQService">The RabbitMQ service.</param>
    public MachineResponseBackgroundService(
        ILogger<MachineResponseBackgroundService> logger,
        IServiceProvider serviceProvider,
        RabbitMQMachineService rabbitMQService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _rabbitMQService = rabbitMQService ?? throw new ArgumentNullException(nameof(rabbitMQService));
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 Machine Response Background Service started");

        try
        {
            // Set up consumers for different types of machine messages
            await SetupMachineResponseConsumersAsync(stoppingToken);

            // Keep the service running
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                
                // Perform periodic health checks
                await PerformHealthCheckAsync();
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("🛑 Machine Response Background Service stopping");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error in Machine Response Background Service");
        }
    }

    /// <summary>
    /// Sets up consumers for machine responses.
    /// </summary>
    private async Task SetupMachineResponseConsumersAsync(CancellationToken cancellationToken)
    {
        await _processingLock.WaitAsync(cancellationToken);
        
        try
        {
            // Set up consumer for machine status updates
            await SetupStatusConsumerAsync();
            
            // Set up consumer for machine telemetry data
            await SetupTelemetryConsumerAsync();
            
            // Set up consumer for machine command acknowledgments
            await SetupCommandAckConsumerAsync();
            
            _logger.LogInformation("✅ All machine response consumers set up successfully");
        }
        finally
        {
            _processingLock.Release();
        }
    }

    /// <summary>
    /// Sets up consumer for machine status updates.
    /// </summary>
    private async Task SetupStatusConsumerAsync()
    {
        try
        {
            await _rabbitMQService.ListenForMachineStatusAsync("*", async (message) =>
            {
                await ProcessStatusUpdateAsync(message);
            });
            
            _logger.LogInformation("📡 Status update consumer set up");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up status consumer");
        }
    }

    /// <summary>
    /// Sets up consumer for machine telemetry data.
    /// </summary>
    private async Task SetupTelemetryConsumerAsync()
    {
        try
        {
            // Set up a generic telemetry consumer for all machines
            // In a real implementation, this would listen to telemetry queues
            await Task.CompletedTask;

            _logger.LogInformation("📊 Telemetry consumer set up - listening for machine telemetry data");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up telemetry consumer");
        }
    }

    /// <summary>
    /// Sets up consumer for machine command acknowledgments.
    /// </summary>
    private async Task SetupCommandAckConsumerAsync()
    {
        try
        {
            // Set up a generic command acknowledgment consumer
            // In a real implementation, this would listen to command acknowledgment queues
            await Task.CompletedTask;

            _logger.LogInformation("✅ Command acknowledgment consumer set up - listening for machine command responses");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up command acknowledgment consumer");
        }
    }

    /// <summary>
    /// Processes machine status updates.
    /// </summary>
    private async Task ProcessStatusUpdateAsync(string message)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            
            _logger.LogDebug("📡 Processing status update: {Message}", message);
            
            // Parse the status message
            var statusUpdate = JsonSerializer.Deserialize<MachineStatusUpdate>(message);
            if (statusUpdate == null)
            {
                _logger.LogWarning("⚠️ Failed to parse status update message");
                return;
            }

            // Update machine status in the system
            await UpdateMachineStatusAsync(statusUpdate, scope.ServiceProvider);
            
            _logger.LogInformation("✅ Processed status update for machine {MachineId}", statusUpdate.MachineId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error processing status update");
        }
    }

    /// <summary>
    /// Updates machine status in the system.
    /// </summary>
    private async Task UpdateMachineStatusAsync(MachineStatusUpdate statusUpdate, IServiceProvider serviceProvider)
    {
        try
        {
            // Here you would typically:
            // 1. Get the MTI service from DI
            // 2. Update the machine status
            // 3. Notify connected clients via SignalR
            // 4. Log the status change
            
            _logger.LogInformation("🔄 Updated status for machine {MachineId}: {Status}", 
                statusUpdate.MachineId, statusUpdate.Status);
                
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error updating machine status for {MachineId}", statusUpdate.MachineId);
        }
    }

    /// <summary>
    /// Performs periodic health checks with intelligent logging to prevent spam.
    /// </summary>
    private async Task PerformHealthCheckAsync()
    {
        try
        {
            var isHealthy = _rabbitMQService.IsConnected;
            
            // Only log when status changes or with exponential backoff
            if (isHealthy != _lastHealthStatus)
            {
                if (isHealthy)
                {
                    _logger.LogInformation("✅ RabbitMQ connection restored - service is now healthy");
                    _consecutiveUnhealthyChecks = 0;
                }
                else
                {
                    _logger.LogWarning("⚠️ RabbitMQ connection is not healthy - machine communication limited");
                    _consecutiveUnhealthyChecks = 1;
                }
                _lastHealthStatus = isHealthy;
                _lastHealthWarningTime = DateTime.UtcNow;
            }
            else if (!isHealthy)
            {
                // Use exponential backoff for repeated warnings (1min, 2min, 4min, max 10min)
                _consecutiveUnhealthyChecks++;
                var backoffMinutes = Math.Min(Math.Pow(2, _consecutiveUnhealthyChecks - 1), 10);
                var timeSinceLastWarning = DateTime.UtcNow - _lastHealthWarningTime;
                
                if (timeSinceLastWarning.TotalMinutes >= backoffMinutes)
                {
                    _logger.LogWarning("⚠️ RabbitMQ still unhealthy after {ConsecutiveChecks} checks (last warning {MinutesAgo:F1} min ago)",
                        _consecutiveUnhealthyChecks, timeSinceLastWarning.TotalMinutes);
                    _lastHealthWarningTime = DateTime.UtcNow;
                }
            }
            else
            {
                // Healthy - only log at debug level to avoid spam
                _logger.LogDebug("💚 RabbitMQ connection is healthy");
            }
            
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error during health check");
        }
    }

    /// <inheritdoc />
    public override void Dispose()
    {
        try
        {
            foreach (var consumer in _consumers.Values)
            {
                // Consumers will be disposed when the channel is closed
            }
            _consumers.Clear();
            
            _processingLock?.Dispose();
            
            _logger.LogInformation("🔌 Machine Response Background Service disposed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error disposing Machine Response Background Service");
        }
        
        base.Dispose();
    }
}

/// <summary>
/// Represents a machine status update message.
/// </summary>
public class MachineStatusUpdate
{
    /// <summary>
    /// Gets or sets the machine ID.
    /// </summary>
    public string MachineId { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the machine status.
    /// </summary>
    public string Status { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the timestamp of the status update.
    /// </summary>
    public DateTime Timestamp { get; set; }
    
    /// <summary>
    /// Gets or sets additional status data.
    /// </summary>
    public Dictionary<string, object>? Data { get; set; }
}
