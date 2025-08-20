using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ
{
    /// <summary>
    /// Factory for creating and managing RabbitMQ connections.
    /// </summary>
    public class RabbitMQConnectionFactory : IDisposable
    {
        private readonly RabbitMQOptions _options;
        private readonly ILogger<RabbitMQConnectionFactory> _logger;
        private IConnection? _connection;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="RabbitMQConnectionFactory"/> class.
        /// </summary>
        /// <param name="options">The RabbitMQ options.</param>
        /// <param name="logger">The logger.</param>
        public RabbitMQConnectionFactory(RabbitMQOptions options, ILogger<RabbitMQConnectionFactory> logger)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets an active RabbitMQ connection, creating one if needed.
        /// </summary>
        /// <returns>A RabbitMQ connection.</returns>
        public async Task<IConnection> GetConnectionAsync()
        {
            if (_connection?.IsOpen == true)
            {
                return _connection;
            }

            _logger.LogInformation("Creating new RabbitMQ connection to {Host}:{Port}", _options.HostName, _options.Port);

            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _options.HostName,
                    Port = _options.Port,
                    UserName = _options.UserName,
                    Password = _options.Password,
                    VirtualHost = _options.VirtualHost,
                    AutomaticRecoveryEnabled = _options.AutomaticRecoveryEnabled,
                    NetworkRecoveryInterval = TimeSpan.FromSeconds(_options.NetworkRecoveryIntervalSeconds),
                    RequestedConnectionTimeout = TimeSpan.FromSeconds(_options.ConnectionTimeoutSeconds),
                    RequestedHeartbeat = TimeSpan.FromSeconds(60)
                };

                _connection = factory.CreateConnection("NexusCore-ConnectionFactory");
                _logger.LogInformation("✅ RabbitMQ connection established successfully");

                return _connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to create RabbitMQ connection");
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
                    _logger.LogInformation("RabbitMQ connection disposed");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error disposing RabbitMQ connection");
                }
            }

            _disposed = true;
        }
    }
}