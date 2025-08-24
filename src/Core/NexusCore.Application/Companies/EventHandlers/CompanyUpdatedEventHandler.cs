using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Domain.Common;
using NexusCore.Domain.Companies.Events;
using NexusCore.Domain.Companies.IntegrationEvents;

namespace NexusCore.Application.Companies.EventHandlers;

/// <summary>
/// Handles the CompanyUpdatedEvent domain event and publishes corresponding integration events.
/// </summary>
public class CompanyUpdatedEventHandler : INotificationHandler<CompanyUpdatedEvent>
{
    private readonly ILogger<CompanyUpdatedEventHandler> _logger;
    private readonly IIntegrationEventPublisher _integrationEventPublisher;

    public CompanyUpdatedEventHandler(
        ILogger<CompanyUpdatedEventHandler> logger,
        IIntegrationEventPublisher integrationEventPublisher)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _integrationEventPublisher = integrationEventPublisher ?? throw new ArgumentNullException(nameof(integrationEventPublisher));
    }

    /// <summary>
    /// Handles the CompanyUpdatedEvent.
    /// </summary>
    /// <param name="notification">The domain event.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task Handle(CompanyUpdatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Handling CompanyUpdatedEvent for company {CompanyId}. Updated field: {FieldName}, Old value: {OldValue}, New value: {NewValue}",
                notification.AggregateId, notification.FieldName, notification.OldValue, notification.NewValue);

            // Create updated properties dictionary from the single field update
            var updatedProperties = new Dictionary<string, object>
            {
                { notification.FieldName, notification.NewValue ?? string.Empty }
            };

            // For integration events, we need the company name
            // In a real implementation, you might need to fetch this from a repository
            var companyName = notification.Metadata.TryGetValue("CompanyName", out var name)
                ? name.ToString() ?? "Unknown Company"
                : "Unknown Company";

            // Create and publish integration event for external systems
            var integrationEvent = new CompanyUpdatedIntegrationEvent(
                notification.AggregateId,
                companyName,
                updatedProperties,
                notification.OccurredAt,
                notification.TriggeredBy);

            // Set correlation and trigger information
            if (notification.CorrelationId.HasValue)
                integrationEvent.SetCorrelationId(notification.CorrelationId.Value);
            
            if (!string.IsNullOrEmpty(notification.TriggeredBy))
                integrationEvent.SetTriggeredBy(notification.TriggeredBy);

            await _integrationEventPublisher.PublishAsync(integrationEvent, cancellationToken);

            _logger.LogInformation("Successfully published CompanyUpdatedIntegrationEvent for company {CompanyId}",
                notification.AggregateId);

            // Here you could add other business logic like:
            // - Invalidating caches
            // - Updating search indexes
            // - Notifying related systems
            // - Triggering data synchronization
            // - Sending notifications to users
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling CompanyUpdatedEvent for company {CompanyId}",
                notification.AggregateId);
            throw;
        }
    }
}
