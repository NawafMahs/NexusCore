namespace NexusCore.Messaging.RabbitMQ.Abstractions;

/// <summary>
/// Interface for a message broker that provides low-level messaging capabilities.
/// This is the foundation layer for the event bus.
/// </summary>
public interface IMessageBroker : IDisposable
{
    /// <summary>
    /// Publishes a message to the specified exchange with routing key.
    /// </summary>
    /// <typeparam name="T">The type of message to publish.</typeparam>
    /// <param name="exchange">The exchange to publish to.</param>
    /// <param name="routingKey">The routing key for message routing.</param>
    /// <param name="message">The message to publish.</param>
    /// <param name="options">Optional publishing options.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task PublishAsync<T>(string exchange, string routingKey, T message, PublishOptions? options = null, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Subscribes to messages from the specified queue.
    /// </summary>
    /// <typeparam name="T">The expected message type.</typeparam>
    /// <param name="queueName">The queue to subscribe to.</param>
    /// <param name="handler">The handler to process received messages.</param>
    /// <param name="options">Optional subscription options.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task SubscribeAsync<T>(string queueName, Func<T, MessageContext, Task> handler, SubscriptionOptions? options = null, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Creates an exchange if it doesn't exist.
    /// </summary>
    /// <param name="exchangeName">The name of the exchange.</param>
    /// <param name="exchangeType">The type of exchange (direct, topic, fanout, headers).</param>
    /// <param name="durable">Whether the exchange should survive broker restarts.</param>
    /// <param name="autoDelete">Whether the exchange should be deleted when no longer in use.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeclareExchangeAsync(string exchangeName, string exchangeType = "topic", bool durable = true, bool autoDelete = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a queue if it doesn't exist.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="durable">Whether the queue should survive broker restarts.</param>
    /// <param name="exclusive">Whether the queue should be exclusive to this connection.</param>
    /// <param name="autoDelete">Whether the queue should be deleted when no longer in use.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeclareQueueAsync(string queueName, bool durable = true, bool exclusive = false, bool autoDelete = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Binds a queue to an exchange with a routing key.
    /// </summary>
    /// <param name="queueName">The name of the queue.</param>
    /// <param name="exchangeName">The name of the exchange.</param>
    /// <param name="routingKey">The routing key for binding.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task BindQueueAsync(string queueName, string exchangeName, string routingKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the health status of the message broker connection.
    /// </summary>
    /// <returns>True if the connection is healthy, false otherwise.</returns>
    bool IsHealthy { get; }
}

/// <summary>
/// Options for publishing messages.
/// </summary>
public class PublishOptions
{
    /// <summary>
    /// Whether the message should be persistent.
    /// </summary>
    public bool Persistent { get; set; } = true;

    /// <summary>
    /// Message expiration time in milliseconds.
    /// </summary>
    public int? ExpirationMs { get; set; }

    /// <summary>
    /// Message priority (0-255).
    /// </summary>
    public byte? Priority { get; set; }

    /// <summary>
    /// Custom headers for the message.
    /// </summary>
    public Dictionary<string, object>? Headers { get; set; }

    /// <summary>
    /// Correlation ID for tracking related messages.
    /// </summary>
    public string? CorrelationId { get; set; }

    /// <summary>
    /// Reply-to queue for response messages.
    /// </summary>
    public string? ReplyTo { get; set; }
}

/// <summary>
/// Options for subscribing to messages.
/// </summary>
public class SubscriptionOptions
{
    /// <summary>
    /// Whether to automatically acknowledge messages.
    /// </summary>
    public bool AutoAck { get; set; } = false;

    /// <summary>
    /// Maximum number of unacknowledged messages.
    /// </summary>
    public ushort PrefetchCount { get; set; } = 10;

    /// <summary>
    /// Whether to enable dead letter exchange for failed messages.
    /// </summary>
    public bool EnableDeadLetter { get; set; } = true;

    /// <summary>
    /// Maximum number of retry attempts.
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Delay between retry attempts in milliseconds.
    /// </summary>
    public int RetryDelayMs { get; set; } = 1000;
}

/// <summary>
/// Context information for a received message.
/// </summary>
public class MessageContext
{
    /// <summary>
    /// Unique identifier for the message.
    /// </summary>
    public string MessageId { get; set; } = string.Empty;

    /// <summary>
    /// Correlation ID for tracking related messages.
    /// </summary>
    public string? CorrelationId { get; set; }

    /// <summary>
    /// When the message was received.
    /// </summary>
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The exchange the message was published to.
    /// </summary>
    public string Exchange { get; set; } = string.Empty;

    /// <summary>
    /// The routing key used for the message.
    /// </summary>
    public string RoutingKey { get; set; } = string.Empty;

    /// <summary>
    /// Custom headers from the message.
    /// </summary>
    public Dictionary<string, object> Headers { get; set; } = new();

    /// <summary>
    /// Number of times this message has been redelivered.
    /// </summary>
    public int DeliveryCount { get; set; }

    /// <summary>
    /// Acknowledges the message as successfully processed.
    /// </summary>
    public Func<Task>? Ack { get; set; }

    /// <summary>
    /// Rejects the message and optionally requeues it.
    /// </summary>
    public Func<bool, Task>? Nack { get; set; }
}
