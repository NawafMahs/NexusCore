using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.IntegrationEvents;

/// <summary>
/// Integration event raised when a company is updated.
/// This event is published to external systems and other bounded contexts.
/// </summary>
public sealed class CompanyUpdatedIntegrationEvent : IntegrationEvent
{
    /// <summary>
    /// The name of the updated company.
    /// </summary>
    public string CompanyName { get; }

    /// <summary>
    /// The properties that were updated.
    /// </summary>
    public Dictionary<string, object> UpdatedProperties { get; }

    /// <summary>
    /// The user who performed the update.
    /// </summary>
    public string? UpdatedBy { get; }

    /// <summary>
    /// When the company was updated.
    /// </summary>
    public DateTime UpdatedAt { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CompanyUpdatedIntegrationEvent"/> class.
    /// </summary>
    /// <param name="companyId">The ID of the updated company.</param>
    /// <param name="companyName">The name of the company.</param>
    /// <param name="updatedProperties">The properties that were updated.</param>
    /// <param name="updatedAt">When the company was updated.</param>
    /// <param name="updatedBy">The user who performed the update.</param>
    public CompanyUpdatedIntegrationEvent(
        Guid companyId,
        string companyName,
        Dictionary<string, object> updatedProperties,
        DateTime updatedAt,
        string? updatedBy = null)
        : base(companyId, "Company", "NexusCore.Dashboard")
    {
        CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        UpdatedProperties = updatedProperties ?? throw new ArgumentNullException(nameof(updatedProperties));
        UpdatedAt = updatedAt;
        UpdatedBy = updatedBy;

        if (!string.IsNullOrEmpty(updatedBy))
        {
            SetTriggeredBy(updatedBy);
        }

        // Add metadata for external systems
        AddMetadata("CompanyName", companyName);
        AddMetadata("UpdatedPropertyCount", updatedProperties.Count);
        AddMetadata("UpdatedPropertyNames", string.Join(", ", updatedProperties.Keys));
        AddMetadata("UpdatedAt", updatedAt);
    }
}
