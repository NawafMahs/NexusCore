using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Domain.Common;
using NexusCore.Domain.Companies.Events;
using NexusCore.Domain.Companies.IntegrationEvents;

namespace NexusCore.Application.Companies.EventHandlers;

/// <summary>
/// Handles the BranchCreatedEvent domain event and publishes corresponding integration events.
/// </summary>
public class BranchCreatedEventHandler : INotificationHandler<BranchCreatedEvent>
{
    private readonly ILogger<BranchCreatedEventHandler> _logger;
    private readonly IIntegrationEventPublisher _integrationEventPublisher;

    public BranchCreatedEventHandler(
        ILogger<BranchCreatedEventHandler> logger,
        IIntegrationEventPublisher integrationEventPublisher)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _integrationEventPublisher = integrationEventPublisher ?? throw new ArgumentNullException(nameof(integrationEventPublisher));
    }

    /// <summary>
    /// Handles the BranchCreatedEvent.
    /// </summary>
    /// <param name="notification">The domain event.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task Handle(BranchCreatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Handling BranchCreatedEvent for branch {BranchId} - {BranchName} in company {CompanyId}",
                notification.BranchId, notification.BranchName, notification.CompanyId);

            // For integration events, we need the company name
            // In a real implementation, you might need to fetch this from a repository
            // For now, we'll use a placeholder or get it from metadata
            var companyName = notification.Metadata.TryGetValue("CompanyName", out var name) 
                ? name.ToString() ?? "Unknown Company"
                : "Unknown Company";

            // Create and publish integration event for external systems
            var integrationEvent = new BranchCreatedIntegrationEvent(
                notification.BranchId,
                notification.BranchName,
                notification.Address,
                notification.PhoneNumber,
                notification.Email,
                notification.IsActive,
                notification.CompanyId,
                companyName,
                notification.OccurredAt);

            // Set correlation and trigger information
            if (notification.CorrelationId.HasValue)
                integrationEvent.SetCorrelationId(notification.CorrelationId.Value);
            
            if (!string.IsNullOrEmpty(notification.TriggeredBy))
                integrationEvent.SetTriggeredBy(notification.TriggeredBy);

            await _integrationEventPublisher.PublishAsync(integrationEvent, cancellationToken);

            _logger.LogInformation("Successfully published BranchCreatedIntegrationEvent for branch {BranchId}",
                notification.BranchId);

            // Here you could add other business logic like:
            // - Setting up default branch configurations
            // - Creating branch-specific resources
            // - Notifying regional managers
            // - Updating location-based services
            // - Initializing branch analytics
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling BranchCreatedEvent for branch {BranchId}",
                notification.BranchId);
            throw;
        }
    }
}
