using NexusCore.Domain.Common;

namespace NexusCore.Messaging.RabbitMQ.Abstractions;

/// <summary>
/// Interface for an event bus that handles both domain events and integration events.
/// Provides a clean abstraction over the underlying message broker.
/// </summary>
public interface IEventBus
{
    /// <summary>
    /// Publishes a domain event for in-process handling.
    /// </summary>
    /// <param name="domainEvent">The domain event to publish.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task PublishDomainEventAsync(DomainEvent domainEvent, CancellationToken cancellationToken = default);

    /// <summary>
    /// Publishes an integration event to external systems via message broker.
    /// </summary>
    /// <param name="integrationEvent">The integration event to publish.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task PublishIntegrationEventAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to integration events of a specific type.
    /// </summary>
    /// <typeparam name="T">The type of integration event to subscribe to.</typeparam>
    /// <param name="handler">The handler to process received events.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken = default) where T : IntegrationEvent;

    /// <summary>
    /// Subscribes to integration events of a specific type with error handling.
    /// </summary>
    /// <typeparam name="T">The type of integration event to subscribe to.</typeparam>
    /// <param name="handler">The handler to process received events.</param>
    /// <param name="errorHandler">The error handler for failed processing.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task SubscribeAsync<T>(Func<T, Task> handler, Func<T, Exception, Task> errorHandler, CancellationToken cancellationToken = default) where T : IntegrationEvent;

    /// <summary>
    /// Unsubscribes from integration events of a specific type.
    /// </summary>
    /// <typeparam name="T">The type of integration event to unsubscribe from.</typeparam>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UnsubscribeAsync<T>(CancellationToken cancellationToken = default) where T : IntegrationEvent;
}
