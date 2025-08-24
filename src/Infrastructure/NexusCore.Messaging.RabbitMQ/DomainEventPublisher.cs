using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Domain.Common;

namespace NexusCore.Messaging.RabbitMQ;

/// <summary>
/// Implementation of domain event publisher using MediatR for in-process event handling.
/// </summary>
public class DomainEventPublisher : IDomainEventPublisher
{
    private readonly ILogger<DomainEventPublisher> _logger;
    private readonly IMediator _mediator;

    public DomainEventPublisher(ILogger<DomainEventPublisher> logger, IMediator mediator)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    /// <inheritdoc />
    public async Task PublishAsync(DomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        if (domainEvent == null)
            throw new ArgumentNullException(nameof(domainEvent));

        try
        {
            _logger.LogDebug("Publishing domain event {EventType} for aggregate {AggregateId}",
                domainEvent.EventType, domainEvent.AggregateId);

            await _mediator.Publish(domainEvent, cancellationToken);

            _logger.LogDebug("Successfully published domain event {EventType} for aggregate {AggregateId}",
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
    public async Task PublishAsync(IEnumerable<DomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        if (domainEvents == null)
            throw new ArgumentNullException(nameof(domainEvents));

        var events = domainEvents.ToList();
        if (!events.Any())
            return;

        try
        {
            _logger.LogDebug("Publishing {EventCount} domain events", events.Count);

            var publishTasks = events.Select(domainEvent => PublishAsync(domainEvent, cancellationToken));
            await Task.WhenAll(publishTasks);

            _logger.LogDebug("Successfully published {EventCount} domain events", events.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish {EventCount} domain events", events.Count);
            throw;
        }
    }
}
