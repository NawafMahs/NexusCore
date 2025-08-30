using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ;

/// <summary>
/// Factory for creating and managing RabbitMQ connections.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="RabbitMQConnectionFactory"/> class.
/// </remarks>
/// <param name="options">The RabbitMQ options.</param>
/// <param name="logger">The logger.</param>
public class RabbitMQConnectionFactory
    (RabbitMQOptions options,
    ILogger<RabbitMQConnectionFactory> logger) : IDisposable
{

    private IConnection? _connection;
    private bool _disposed;

    /// <summary>
    /// Gets an active RabbitMQ connection, creating one if needed.
    /// </summary>
    /// <returns>A RabbitMQ connection.</returns>
    public IConnection GetConnection()
    {
        if (_connection?.IsOpen == true)
                        return _connection;


        logger.LogInformation("Creating new RabbitMQ connection to {Host}:{Port}", options.HostName, options.Port);

        try
        {
            var factory = new ConnectionFactory
            {
                HostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? options.HostName,
                Port = int.Parse(Environment.GetEnvironmentVariable("RABBITMQ_PORT") ?? options.Port.ToString()),
                UserName = Environment.GetEnvironmentVariable("RABBITMQ_USERNAME") ?? options.UserName,
                Password = Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? options.Password,
                VirtualHost = Environment.GetEnvironmentVariable("RABBITMQ_VHOST") ?? options.VirtualHost,
                AutomaticRecoveryEnabled = options.AutomaticRecoveryEnabled,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(options.NetworkRecoveryIntervalSeconds),
                RequestedConnectionTimeout = TimeSpan.FromSeconds(options.ConnectionTimeoutSeconds),
                RequestedHeartbeat = TimeSpan.FromSeconds(60)
            };

            _connection = factory.CreateConnection("NexusCore-ConnectionFactory");
            logger.LogInformation("✅ RabbitMQ connection established successfully");

            return _connection;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Failed to create RabbitMQ connection");
            throw;
        }
    }

    /// <summary>
    /// Disposes the connection factory and any open connections.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Disposes the connection factory and any open connections.
    /// </summary>
    /// <param name="disposing">Whether the method was called from Dispose().</param>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            try
            {
                _connection?.Close();
                _connection?.Dispose();
                logger.LogInformation("RabbitMQ connection disposed");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error disposing RabbitMQ connection");
            }
        }

        _disposed = true;
    }
}