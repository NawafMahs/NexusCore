using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Domain.Common;
using NexusCore.Messaging.RabbitMQ.Abstractions;
using System.Collections.Concurrent;

namespace NexusCore.Messaging.RabbitMQ;

/// <summary>
/// Event bus implementation that handles both domain events (in-process) and integration events (cross-service).
/// Provides a clean separation between internal domain events and external integration events.
/// </summary>
public class RabbitMQEventBus : IEventBus
{
    private readonly ILogger<RabbitMQEventBus> _logger;
    private readonly IMediator _mediator;
    private readonly IMessageBroker _messageBroker;
    private readonly ConcurrentDictionary<Type, string> _eventTypeToExchange = new();
    private readonly ConcurrentDictionary<Type, string> _eventTypeToQueue = new();

    // Exchange and queue naming conventions
    private const string DOMAIN_EVENTS_EXCHANGE = "nexuscore.domain.events";
    private const string INTEGRATION_EVENTS_EXCHANGE = "nexuscore.integration.events";
    private const string COMPANY_EVENTS_QUEUE = "nexuscore.company.events";
    private const string BRANCH_EVENTS_QUEUE = "nexuscore.branch.events";
    private const string MACHINE_EVENTS_QUEUE = "nexuscore.machine.events";
    private const string RECIPE_EVENTS_QUEUE = "nexuscore.recipe.events";

    public RabbitMQEventBus(
        ILogger<RabbitMQEventBus> logger,
        IMediator mediator,
        IMessageBroker messageBroker)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _messageBroker = messageBroker ?? throw new ArgumentNullException(nameof(messageBroker));

        InitializeEventMappings();
    }

    /// <inheritdoc />
    public async Task PublishDomainEventAsync(DomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        if (domainEvent == null)
            throw new ArgumentNullException(nameof(domainEvent));

        try
        {
            // Publish domain event in-process using MediatR
            await _mediator.Publish(domainEvent, cancellationToken);

            _logger.LogDebug("Published domain event {EventType} for aggregate {AggregateId}",
                domainEvent.EventType, domainEvent.AggregateId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish domain event {EventType} for aggregate {AggregateId}",
                domainEvent.EventType, domainEvent.AggregateId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task PublishIntegrationEventAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        if (integrationEvent == null)
            throw new ArgumentNullException(nameof(integrationEvent));

        try
        {
            var exchange = GetExchangeForEventType(integrationEvent.GetType());
            var routingKey = GetRoutingKeyForEvent(integrationEvent);

            var publishOptions = new PublishOptions
            {
                Persistent = true,
                CorrelationId = integrationEvent.CorrelationId?.ToString(),
                Headers = new Dictionary<string, object>
                {
                    { "EventType", integrationEvent.EventType },
                    { "AggregateType", integrationEvent.AggregateType },
                    { "PublishedBy", integrationEvent.PublishedBy },
                    { "EventVersion", integrationEvent.EventVersion }
                }
            };

            await _messageBroker.PublishAsync(exchange, routingKey, integrationEvent, publishOptions, cancellationToken);

            _logger.LogInformation("Published integration event {EventType} for aggregate {AggregateId} to exchange {Exchange}",
                integrationEvent.EventType, integrationEvent.AggregateId, exchange);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish integration event {EventType} for aggregate {AggregateId}",
                integrationEvent.EventType, integrationEvent.AggregateId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken = default) where T : IntegrationEvent
    {
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        try
        {
            var queueName = GetQueueForEventType(typeof(T));
            var exchange = GetExchangeForEventType(typeof(T));
            var routingKey = GetRoutingKeyForEventType(typeof(T));

            // Ensure exchange and queue exist
            await _messageBroker.DeclareExchangeAsync(exchange, cancellationToken: cancellationToken);
            await _messageBroker.DeclareQueueAsync(queueName, cancellationToken: cancellationToken);
            await _messageBroker.BindQueueAsync(queueName, exchange, routingKey, cancellationToken);

            // Subscribe to the queue
            await _messageBroker.SubscribeAsync<T>(queueName, async (integrationEvent, context) =>
            {
                try
                {
                    await handler(integrationEvent);
                    _logger.LogDebug("Successfully processed integration event {EventType} from queue {QueueName}",
                        typeof(T).Name, queueName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing integration event {EventType} from queue {QueueName}",
                        typeof(T).Name, queueName);
                    throw;
                }
            }, new SubscriptionOptions
            {
                AutoAck = false,
                PrefetchCount = 10,
                EnableDeadLetter = true,
                MaxRetries = 3,
                RetryDelayMs = 1000
            }, cancellationToken);

            _logger.LogInformation("Subscribed to integration events of type {EventType} on queue {QueueName}",
                typeof(T).Name, queueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to subscribe to integration events of type {EventType}",
                typeof(T).Name);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task SubscribeAsync<T>(Func<T, Task> handler, Func<T, Exception, Task> errorHandler, CancellationToken cancellationToken = default) where T : IntegrationEvent
    {
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));
        if (errorHandler == null)
            throw new ArgumentNullException(nameof(errorHandler));

        await SubscribeAsync<T>(async (integrationEvent) =>
        {
            try
            {
                await handler(integrationEvent);
            }
            catch (Exception ex)
            {
                await errorHandler(integrationEvent, ex);
                throw; // Re-throw to trigger retry logic
            }
        }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task UnsubscribeAsync<T>(CancellationToken cancellationToken = default) where T : IntegrationEvent
    {
        // Implementation would depend on the message broker's capabilities
        // For RabbitMQ, this might involve canceling consumers
        await Task.CompletedTask;
        
        _logger.LogInformation("Unsubscribed from integration events of type {EventType}",
            typeof(T).Name);
    }

    private void InitializeEventMappings()
    {
        // Map event types to exchanges
        _eventTypeToExchange[typeof(IntegrationEvent)] = INTEGRATION_EVENTS_EXCHANGE;

        // Map event types to queues based on aggregate type
        _eventTypeToQueue[typeof(IntegrationEvent)] = "nexuscore.default.events";
    }

    private string GetExchangeForEventType(Type eventType)
    {
        return _eventTypeToExchange.GetValueOrDefault(eventType, INTEGRATION_EVENTS_EXCHANGE);
    }

    private string GetQueueForEventType(Type eventType)
    {
        // Determine queue based on event type or aggregate type
        var eventTypeName = eventType.Name.ToLowerInvariant();
        
        if (eventTypeName.Contains("company"))
            return COMPANY_EVENTS_QUEUE;
        if (eventTypeName.Contains("branch"))
            return BRANCH_EVENTS_QUEUE;
        if (eventTypeName.Contains("machine"))
            return MACHINE_EVENTS_QUEUE;
        if (eventTypeName.Contains("recipe"))
            return RECIPE_EVENTS_QUEUE;

        return _eventTypeToQueue.GetValueOrDefault(eventType, "nexuscore.default.events");
    }

    private string GetRoutingKeyForEvent(IntegrationEvent integrationEvent)
    {
        // Create routing key based on aggregate type and event type
        var aggregateType = integrationEvent.AggregateType.ToLowerInvariant();
        var eventType = integrationEvent.EventType.ToLowerInvariant();
        
        return $"{aggregateType}.{eventType}";
    }

    private string GetRoutingKeyForEventType(Type eventType)
    {
        // Create routing key pattern for subscription
        var eventTypeName = eventType.Name.ToLowerInvariant();
        
        if (eventTypeName.Contains("company"))
            return "company.*";
        if (eventTypeName.Contains("branch"))
            return "branch.*";
        if (eventTypeName.Contains("machine"))
            return "machine.*";
        if (eventTypeName.Contains("recipe"))
            return "recipe.*";

        return "#"; // Subscribe to all events
    }
}
