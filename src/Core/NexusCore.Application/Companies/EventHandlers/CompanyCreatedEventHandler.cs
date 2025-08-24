using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Domain.Common;
using NexusCore.Domain.Companies.Events;
using NexusCore.Domain.Companies.IntegrationEvents;

namespace NexusCore.Application.Companies.EventHandlers;

/// <summary>
/// Handles the CompanyCreatedEvent domain event and publishes corresponding integration events.
/// </summary>
public class CompanyCreatedEventHandler : INotificationHandler<CompanyCreatedEvent>
{
    private readonly ILogger<CompanyCreatedEventHandler> _logger;
    private readonly IIntegrationEventPublisher _integrationEventPublisher;

    public CompanyCreatedEventHandler(
        ILogger<CompanyCreatedEventHandler> logger,
        IIntegrationEventPublisher integrationEventPublisher)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _integrationEventPublisher = integrationEventPublisher ?? throw new ArgumentNullException(nameof(integrationEventPublisher));
    }

    /// <summary>
    /// Handles the CompanyCreatedEvent.
    /// </summary>
    /// <param name="notification">The domain event.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task Handle(CompanyCreatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Handling CompanyCreatedEvent for company {CompanyId} - {CompanyName}",
                notification.AggregateId, notification.CompanyName);

            // Create and publish integration event for external systems
            var integrationEvent = new CompanyCreatedIntegrationEvent(
                notification.AggregateId,
                notification.CompanyName,
                notification.Address,
                notification.PhoneNumber,
                notification.Email,
                notification.IsActive,
                notification.OccurredAt);

            // Set correlation and trigger information
            if (notification.CorrelationId.HasValue)
                integrationEvent.SetCorrelationId(notification.CorrelationId.Value);
            
            if (!string.IsNullOrEmpty(notification.TriggeredBy))
                integrationEvent.SetTriggeredBy(notification.TriggeredBy);

            await _integrationEventPublisher.PublishAsync(integrationEvent, cancellationToken);

            _logger.LogInformation("Successfully published CompanyCreatedIntegrationEvent for company {CompanyId}",
                notification.AggregateId);

            // Here you could add other business logic like:
            // - Sending welcome emails
            // - Creating default settings
            // - Notifying administrators
            // - Updating analytics/reporting systems
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling CompanyCreatedEvent for company {CompanyId}",
                notification.AggregateId);
            throw;
        }
    }
}
