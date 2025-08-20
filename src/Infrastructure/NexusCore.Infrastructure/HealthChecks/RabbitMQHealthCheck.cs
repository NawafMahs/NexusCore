using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using NexusCore.Infrastructure.Messaging.RabbitMQ;

namespace NexusCore.Infrastructure.HealthChecks;

/// <summary>
/// Health check for RabbitMQ connectivity and queue status.
/// </summary>
public class RabbitMQHealthCheck : IHealthCheck
{
    private readonly ILogger<RabbitMQHealthCheck> _logger;
    private readonly RabbitMQMachineService _rabbitMQService;

    /// <summary>
    /// Initializes a new instance of the <see cref="RabbitMQHealthCheck"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="rabbitMQService">The RabbitMQ service.</param>
    public RabbitMQHealthCheck(ILogger<RabbitMQHealthCheck> logger, RabbitMQMachineService rabbitMQService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _rabbitMQService = rabbitMQService ?? throw new ArgumentNullException(nameof(rabbitMQService));
    }

    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var isConnected = _rabbitMQService.IsConnected;
            
            if (!isConnected)
            {
                _logger.LogWarning("RabbitMQ health check failed: Not connected");
                return HealthCheckResult.Unhealthy("RabbitMQ is not connected");
            }

            // Additional checks could be added here:
            // - Check queue depths
            // - Check message processing rates
            // - Check for any stuck consumers
            
            var data = new Dictionary<string, object>
            {
                ["connected"] = isConnected,
                ["timestamp"] = DateTime.UtcNow,
                ["service"] = "RabbitMQ Machine Service"
            };

            _logger.LogDebug("RabbitMQ health check passed");
            return HealthCheckResult.Healthy("RabbitMQ is connected and operational", data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RabbitMQ health check failed with exception");
            return HealthCheckResult.Unhealthy("RabbitMQ health check failed", ex);
        }
    }
}
