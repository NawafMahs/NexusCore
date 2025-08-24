namespace NexusCore.Domain.Common;

/// <summary>
/// Base class for integration events that cross bounded context boundaries.
/// Integration events are used for communication between different services or bounded contexts.
/// </summary>
public abstract class IntegrationEvent
{
    /// <summary>
    /// Unique identifier for the integration event.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// When the integration event occurred.
    /// </summary>
    public DateTime OccurredAt { get; }

    /// <summary>
    /// The ID of the aggregate that raised this event.
    /// </summary>
    public Guid AggregateId { get; }

    /// <summary>
    /// The type of aggregate that raised this event.
    /// </summary>
    public string AggregateType { get; }

    /// <summary>
    /// Version number for event schema evolution.
    /// </summary>
    public int EventVersion { get; }

    /// <summary>
    /// The user or system that triggered this event.
    /// </summary>
    public string? TriggeredBy { get; protected set; }

    /// <summary>
    /// Correlation ID for tracking related events across services.
    /// </summary>
    public Guid? CorrelationId { get; protected set; }

    /// <summary>
    /// Additional metadata for the event.
    /// </summary>
    public Dictionary<string, object> Metadata { get; }

    /// <summary>
    /// The name of the service/bounded context that published this event.
    /// </summary>
    public string PublishedBy { get; protected set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="IntegrationEvent"/> class.
    /// </summary>
    /// <param name="aggregateId">The ID of the aggregate raising the event.</param>
    /// <param name="aggregateType">The type of aggregate.</param>
    /// <param name="publishedBy">The service/bounded context publishing the event.</param>
    protected IntegrationEvent(Guid aggregateId, string aggregateType, string publishedBy)
    {
        Id = Guid.NewGuid();
        OccurredAt = DateTime.UtcNow;
        AggregateId = aggregateId;
        AggregateType = aggregateType ?? throw new ArgumentNullException(nameof(aggregateType));
        PublishedBy = publishedBy ?? throw new ArgumentNullException(nameof(publishedBy));
        EventVersion = 1; // Default version
        Metadata = new Dictionary<string, object>();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IntegrationEvent"/> class with custom version.
    /// </summary>
    /// <param name="aggregateId">The ID of the aggregate raising the event.</param>
    /// <param name="aggregateType">The type of aggregate.</param>
    /// <param name="publishedBy">The service/bounded context publishing the event.</param>
    /// <param name="eventVersion">The event schema version.</param>
    protected IntegrationEvent(Guid aggregateId, string aggregateType, string publishedBy, int eventVersion)
    {
        Id = Guid.NewGuid();
        OccurredAt = DateTime.UtcNow;
        AggregateId = aggregateId;
        AggregateType = aggregateType ?? throw new ArgumentNullException(nameof(aggregateType));
        PublishedBy = publishedBy ?? throw new ArgumentNullException(nameof(publishedBy));
        EventVersion = eventVersion;
        Metadata = new Dictionary<string, object>();
    }

    /// <summary>
    /// Gets the event type name for serialization/deserialization.
    /// </summary>
    public virtual string EventType => GetType().Name;

    /// <summary>
    /// Sets the user or system that triggered this event.
    /// </summary>
    /// <param name="triggeredBy">The user or system identifier.</param>
    /// <returns>The event instance for fluent configuration.</returns>
    public IntegrationEvent SetTriggeredBy(string triggeredBy)
    {
        TriggeredBy = triggeredBy;
        return this;
    }

    /// <summary>
    /// Sets the correlation ID for tracking related events.
    /// </summary>
    /// <param name="correlationId">The correlation identifier.</param>
    /// <returns>The event instance for fluent configuration.</returns>
    public IntegrationEvent SetCorrelationId(Guid correlationId)
    {
        CorrelationId = correlationId;
        return this;
    }

    /// <summary>
    /// Adds metadata to the event.
    /// </summary>
    /// <param name="key">The metadata key.</param>
    /// <param name="value">The metadata value.</param>
    /// <returns>The event instance for fluent configuration.</returns>
    public IntegrationEvent AddMetadata(string key, object value)
    {
        Metadata[key] = value;
        return this;
    }

    /// <summary>
    /// Adds multiple metadata entries to the event.
    /// </summary>
    /// <param name="metadata">The metadata to add.</param>
    /// <returns>The event instance for fluent configuration.</returns>
    public IntegrationEvent AddMetadata(Dictionary<string, object> metadata)
    {
        foreach (var kvp in metadata)
        {
            Metadata[kvp.Key] = kvp.Value;
        }
        return this;
    }
}
