using Microsoft.Extensions.Logging;
using NexusCore.Messaging.RabbitMQ.Abstractions;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;

namespace NexusCore.Messaging.RabbitMQ;

/// <summary>
/// Production-ready RabbitMQ message broker implementation with enhanced error handling,
/// resilience patterns, and DDD support.
/// </summary>
public class RabbitMQMessageBroker : IMessageBroker
{
    private readonly ILogger<RabbitMQMessageBroker> _logger;
    private readonly RabbitMQConnectionFactory _connectionFactory;
    private readonly ConcurrentDictionary<string, IModel> _channels = new();
    private readonly ConcurrentDictionary<string, string> _consumerTags = new();
    private readonly SemaphoreSlim _connectionSemaphore = new(1, 1);
    private IConnection? _connection;
    private bool _disposed;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public RabbitMQMessageBroker(ILogger<RabbitMQMessageBroker> logger, RabbitMQConnectionFactory connectionFactory)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    /// <inheritdoc />
    public bool IsHealthy => _connection?.IsOpen == true;

    /// <inheritdoc />
    public async Task PublishAsync<T>(string exchange, string routingKey, T message, PublishOptions? options = null, CancellationToken cancellationToken = default) where T : class
    {
        if (string.IsNullOrEmpty(exchange))
            throw new ArgumentException("Exchange name cannot be null or empty", nameof(exchange));
        if (message == null)
            throw new ArgumentNullException(nameof(message));

        await _connectionSemaphore.WaitAsync(cancellationToken);
        try
        {
            var channel = await GetOrCreateChannelAsync(exchange);
            await DeclareExchangeAsync(exchange, cancellationToken: cancellationToken);

            var messageBody = JsonSerializer.SerializeToUtf8Bytes(message, JsonOptions);
            var properties = channel.CreateBasicProperties();

            // Configure message properties
            options ??= new PublishOptions();
            properties.Persistent = options.Persistent;
            properties.MessageId = Guid.NewGuid().ToString();
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.Type = typeof(T).Name;

            if (options.ExpirationMs.HasValue)
                properties.Expiration = options.ExpirationMs.Value.ToString();
            if (options.Priority.HasValue)
                properties.Priority = options.Priority.Value;
            if (!string.IsNullOrEmpty(options.CorrelationId))
                properties.CorrelationId = options.CorrelationId;
            if (!string.IsNullOrEmpty(options.ReplyTo))
                properties.ReplyTo = options.ReplyTo;

            if (options.Headers?.Any() == true)
            {
                properties.Headers = new Dictionary<string, object>(options.Headers);
            }

            channel.BasicPublish(
                exchange: exchange,
                routingKey: routingKey,
                basicProperties: properties,
                body: messageBody);

            _logger.LogDebug("Published message {MessageType} to exchange {Exchange} with routing key {RoutingKey}",
                typeof(T).Name, exchange, routingKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message {MessageType} to exchange {Exchange}",
                typeof(T).Name, exchange);
            throw;
        }
        finally
        {
            _connectionSemaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task SubscribeAsync<T>(string queueName, Func<T, MessageContext, Task> handler, SubscriptionOptions? options = null, CancellationToken cancellationToken = default) where T : class
    {
        if (string.IsNullOrEmpty(queueName))
            throw new ArgumentException("Queue name cannot be null or empty", nameof(queueName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        await _connectionSemaphore.WaitAsync(cancellationToken);
        try
        {
            var channel = await GetOrCreateChannelAsync(queueName);
            await DeclareQueueAsync(queueName, cancellationToken: cancellationToken);

            options ??= new SubscriptionOptions();
            channel.BasicQos(0, options.PrefetchCount, false);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.Received += async (model, ea) =>
            {
                var context = new MessageContext
                {
                    MessageId = ea.BasicProperties.MessageId ?? Guid.NewGuid().ToString(),
                    CorrelationId = ea.BasicProperties.CorrelationId,
                    ReceivedAt = DateTime.UtcNow,
                    Exchange = ea.Exchange,
                    RoutingKey = ea.RoutingKey,
                    Headers = ea.BasicProperties.Headers?.ToDictionary(h => h.Key, h => h.Value) ?? new(),
                    DeliveryCount = ea.Redelivered ? 1 : 0
                };

                // Set up acknowledgment functions
                context.Ack = () =>
                {
                    channel.BasicAck(ea.DeliveryTag, false);
                    return Task.CompletedTask;
                };

                context.Nack = (requeue) =>
                {
                    channel.BasicNack(ea.DeliveryTag, false, requeue);
                    return Task.CompletedTask;
                };

                try
                {
                    var messageBody = ea.Body.ToArray();
                    var messageJson = Encoding.UTF8.GetString(messageBody);
                    var message = JsonSerializer.Deserialize<T>(messageJson, JsonOptions);

                    if (message != null)
                    {
                        await handler(message, context);
                        
                        if (!options.AutoAck)
                            await context.Ack();
                    }
                    else
                    {
                        _logger.LogWarning("Failed to deserialize message to type {MessageType}", typeof(T).Name);
                        await context.Nack(false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message {MessageType} from queue {QueueName}",
                        typeof(T).Name, queueName);
                    
                    if (!options.AutoAck)
                        await context.Nack(options.MaxRetries > context.DeliveryCount);
                }
            };

            var consumerTag = channel.BasicConsume(
                queue: queueName,
                autoAck: options.AutoAck,
                consumer: consumer);

            _consumerTags.TryAdd(queueName, consumerTag);

            _logger.LogInformation("Subscribed to queue {QueueName} for message type {MessageType}",
                queueName, typeof(T).Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to subscribe to queue {QueueName}", queueName);
            throw;
        }
        finally
        {
            _connectionSemaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task DeclareExchangeAsync(string exchangeName, string exchangeType = "topic", bool durable = true, bool autoDelete = false, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(exchangeName))
            throw new ArgumentException("Exchange name cannot be null or empty", nameof(exchangeName));

        await _connectionSemaphore.WaitAsync(cancellationToken);
        try
        {
            var channel = await GetOrCreateChannelAsync(exchangeName);
            channel.ExchangeDeclare(
                exchange: exchangeName,
                type: exchangeType,
                durable: durable,
                autoDelete: autoDelete);

            _logger.LogDebug("Declared exchange {ExchangeName} of type {ExchangeType}",
                exchangeName, exchangeType);
        }
        finally
        {
            _connectionSemaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task DeclareQueueAsync(string queueName, bool durable = true, bool exclusive = false, bool autoDelete = false, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(queueName))
            throw new ArgumentException("Queue name cannot be null or empty", nameof(queueName));

        await _connectionSemaphore.WaitAsync(cancellationToken);
        try
        {
            var channel = await GetOrCreateChannelAsync(queueName);
            channel.QueueDeclare(
                queue: queueName,
                durable: durable,
                exclusive: exclusive,
                autoDelete: autoDelete);

            _logger.LogDebug("Declared queue {QueueName}", queueName);
        }
        finally
        {
            _connectionSemaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task BindQueueAsync(string queueName, string exchangeName, string routingKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(queueName))
            throw new ArgumentException("Queue name cannot be null or empty", nameof(queueName));
        if (string.IsNullOrEmpty(exchangeName))
            throw new ArgumentException("Exchange name cannot be null or empty", nameof(exchangeName));

        await _connectionSemaphore.WaitAsync(cancellationToken);
        try
        {
            var channel = await GetOrCreateChannelAsync($"{queueName}_{exchangeName}");
            channel.QueueBind(
                queue: queueName,
                exchange: exchangeName,
                routingKey: routingKey);

            _logger.LogDebug("Bound queue {QueueName} to exchange {ExchangeName} with routing key {RoutingKey}",
                queueName, exchangeName, routingKey);
        }
        finally
        {
            _connectionSemaphore.Release();
        }
    }

    private async Task<IModel> GetOrCreateChannelAsync(string channelKey)
    {
        if (_channels.TryGetValue(channelKey, out var existingChannel) && existingChannel.IsOpen)
        {
            return existingChannel;
        }

        // Ensure connection is established
        _connection ??= _connectionFactory.GetConnection();

        var channel = _connection.CreateModel();
        _channels.AddOrUpdate(channelKey, channel, (key, oldChannel) =>
        {
            if (!oldChannel.IsOpen)
            {
                oldChannel.Dispose();
                return channel;
            }
            channel.Dispose();
            return oldChannel;
        });

        await Task.CompletedTask;
        return _channels[channelKey];
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            try
            {
                // Cancel all consumers
                foreach (var kvp in _consumerTags)
                {
                    if (_channels.TryGetValue(kvp.Key, out var channel) && channel.IsOpen)
                    {
                        channel.BasicCancel(kvp.Value);
                    }
                }

                // Close all channels
                foreach (var channel in _channels.Values)
                {
                    channel?.Dispose();
                }

                // Close connection
                _connection?.Dispose();

                _logger.LogInformation("RabbitMQ message broker disposed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing RabbitMQ message broker");
            }
        }

        _disposed = true;
    }
}
