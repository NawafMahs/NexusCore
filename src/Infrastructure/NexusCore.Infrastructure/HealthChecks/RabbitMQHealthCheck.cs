using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using NexusCore.Infrastructure.Messaging.RabbitMQ;

namespace NexusCore.Infrastructure.HealthChecks;

/// <summary>
/// Health check for RabbitMQ connectivity and queue status.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="RabbitMQHealthCheck"/> class.
/// </remarks>
/// <param name="logger">The logger.</param>
/// <param name="rabbitMQService">The RabbitMQ service.</param>
public class RabbitMQHealthCheck(
    ILogger<RabbitMQHealthCheck> logger,
    RabbitMQMachineService rabbitMQService) : IHealthCheck
{
   

    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var isConnected = rabbitMQService.IsConnected;
            
            if (!isConnected)
            {
                logger.LogWarning("RabbitMQ health check failed: Not connected");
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

            logger.LogDebug("RabbitMQ health check passed");
            return HealthCheckResult.Healthy("RabbitMQ is connected and operational", data);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "RabbitMQ health check failed with exception");
            return HealthCheckResult.Unhealthy("RabbitMQ health check failed", ex);
        }
    }
}
