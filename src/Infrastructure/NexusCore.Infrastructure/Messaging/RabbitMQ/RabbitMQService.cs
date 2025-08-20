using System;
using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ
{
    /// <summary>
    /// Implementation of IMessageService using RabbitMQ with proper connection management.
    /// Note: This is a simplified implementation for demonstration.
    /// In production, use the full RabbitMQ.Client implementation.
    /// </summary>
    public class RabbitMQService : IMessageService
    {
        private readonly RabbitMQOptions _options;
        private readonly ILogger<RabbitMQService> _logger;
        private readonly ConcurrentDictionary<string, object> _subscriptions = new();
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="RabbitMQService"/> class.
        /// </summary>
        /// <param name="options">The RabbitMQ options.</param>
        /// <param name="logger">The logger.</param>
        public RabbitMQService(IOptions<RabbitMQOptions> options, ILogger<RabbitMQService> logger)
        {
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Initializes the RabbitMQ service and establishes connection.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task InitializeAsync()
        {
            try
            {
                _logger.LogInformation("RabbitMQ service initialized successfully for {HostName}:{Port}",
                    _options.HostName, _options.Port);

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize RabbitMQ connection");
                throw;
            }
        }

        /// <summary>
        /// Publishes a message to the specified exchange.
        /// </summary>
        /// <typeparam name="T">The type of the message.</typeparam>
        /// <param name="exchange">The exchange to publish to.</param>
        /// <param name="message">The message to publish.</param>
        /// <param name="routingKey">The routing key for the message.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task PublishAsync<T>(string exchange, T message, string routingKey = "") where T : class
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            try
            {
                // Serialize the message for logging
                var messageJson = JsonSerializer.Serialize(message, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                _logger.LogDebug("Published message of type {MessageType} to exchange {Exchange} with routing key {RoutingKey}: {Message}",
                    typeof(T).Name, exchange, routingKey, messageJson);

                // In a real implementation, this would publish to RabbitMQ
                // For now, we'll just log the message
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing message to exchange {Exchange}", exchange);
                throw;
            }
        }

        /// <summary>
        /// Subscribes to messages from the specified exchange.
        /// </summary>
        /// <typeparam name="T">The expected message type.</typeparam>
        /// <param name="exchange">The exchange to subscribe to.</param>
        /// <param name="handler">The handler to process received messages.</param>
        /// <param name="routingKey">The routing key pattern to filter messages.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task SubscribeAsync<T>(string exchange, Func<T, Task> handler, string routingKey = "#") where T : class
        {
            if (handler == null)
                throw new ArgumentNullException(nameof(handler));

            try
            {
                var subscriptionKey = $"{exchange}_{routingKey}_{typeof(T).Name}";
                _subscriptions.TryAdd(subscriptionKey, handler);

                _logger.LogInformation("Subscribed to exchange {Exchange} with routing key {RoutingKey} for message type {MessageType}",
                    exchange, routingKey, typeof(T).Name);

                // In a real implementation, this would set up a RabbitMQ consumer
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error subscribing to exchange {Exchange}", exchange);
                throw;
            }
        }

        /// <summary>
        /// Disposes the RabbitMQ service, closing all channels and connections.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes the RabbitMQ service, closing all channels and connections.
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
                    _subscriptions.Clear();
                    _logger.LogInformation("RabbitMQ service disposed successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error disposing RabbitMQ service");
                }
            }

            _disposed = true;
        }
    }
}