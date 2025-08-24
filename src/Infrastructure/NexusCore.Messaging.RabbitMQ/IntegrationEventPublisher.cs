using Microsoft.Extensions.Logging;
using NexusCore.Domain.Common;
using NexusCore.Messaging.RabbitMQ.Abstractions;

namespace NexusCore.Messaging.RabbitMQ;

/// <summary>
/// Implementation of integration event publisher using the event bus for cross-service communication.
/// </summary>
public class IntegrationEventPublisher : IIntegrationEventPublisher
{
    private readonly ILogger<IntegrationEventPublisher> _logger;
    private readonly IEventBus _eventBus;

    public IntegrationEventPublisher(ILogger<IntegrationEventPublisher> logger, IEventBus eventBus)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
    }

    /// <inheritdoc />
    public async Task PublishAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        if (integrationEvent == null)
            throw new ArgumentNullException(nameof(integrationEvent));

        try
        {
            _logger.LogDebug("Publishing integration event {EventType} for aggregate {AggregateId}",
                integrationEvent.EventType, integrationEvent.AggregateId);

            await _eventBus.PublishIntegrationEventAsync(integrationEvent, cancellationToken);

            _logger.LogInformation("Successfully published integration event {EventType} for aggregate {AggregateId}",
                integrationEvent.EventType, integrationEvent.AggregateId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish integration event {EventType} for aggregate {AggregateId}",
                integrationEvent.EventType, integrationEvent.AggregateId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task PublishAsync(IEnumerable<IntegrationEvent> integrationEvents, CancellationToken cancellationToken = default)
    {
        if (integrationEvents == null)
            throw new ArgumentNullException(nameof(integrationEvents));

        var events = integrationEvents.ToList();
        if (!events.Any())
            return;

        try
        {
            _logger.LogDebug("Publishing {EventCount} integration events", events.Count);

            var publishTasks = events.Select(integrationEvent => PublishAsync(integrationEvent, cancellationToken));
            await Task.WhenAll(publishTasks);

            _logger.LogInformation("Successfully published {EventCount} integration events", events.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish {EventCount} integration events", events.Count);
            throw;
        }
    }
}
