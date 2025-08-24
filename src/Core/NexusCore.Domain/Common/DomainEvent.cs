using MediatR;

namespace NexusCore.Domain.Common;

/// <summary>
/// Base class for all domain events in the system.
/// Domain events capture important state changes within the domain.
/// </summary>
public abstract class DomainEvent : INotification
{
    /// <summary>
    /// Unique identifier for the event.
    /// </summary>
    public Guid EventId { get; }

    /// <summary>
    /// When the event occurred.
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
    /// User or system that triggered the event.
    /// </summary>
    public string? TriggeredBy { get; protected set; }

    /// <summary>
    /// Correlation ID for tracking related events.
    /// </summary>
    public Guid? CorrelationId { get; protected set; }

    /// <summary>
    /// Additional metadata for the event.
    /// </summary>
    public Dictionary<string, object> Metadata { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainEvent"/> class.
    /// </summary>
    /// <param name="aggregateId">The ID of the aggregate raising the event.</param>
    /// <param name="aggregateType">The type of aggregate.</param>
    protected DomainEvent(Guid aggregateId, string aggregateType)
    {
        EventId = Guid.NewGuid();
        OccurredAt = DateTime.UtcNow;
        AggregateId = aggregateId;
        AggregateType = aggregateType ?? throw new ArgumentNullException(nameof(aggregateType));
        EventVersion = 1; // Default version
        Metadata = new Dictionary<string, object>();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainEvent"/> class with custom version.
    /// </summary>
    /// <param name="aggregateId">The ID of the aggregate raising the event.</param>
    /// <param name="aggregateType">The type of aggregate.</param>
    /// <param name="eventVersion">The event schema version.</param>
    protected DomainEvent(Guid aggregateId, string aggregateType, int eventVersion)
    {
        EventId = Guid.NewGuid();
        OccurredAt = DateTime.UtcNow;
        AggregateId = aggregateId;
        AggregateType = aggregateType ?? throw new ArgumentNullException(nameof(aggregateType));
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
    public DomainEvent SetTriggeredBy(string triggeredBy)
    {
        TriggeredBy = triggeredBy;
        return this;
    }

    /// <summary>
    /// Sets the correlation ID for tracking related events.
    /// </summary>
    /// <param name="correlationId">The correlation ID.</param>
    /// <returns>The event instance for fluent configuration.</returns>
    public DomainEvent SetCorrelationId(Guid correlationId)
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
    public DomainEvent AddMetadata(string key, object value)
    {
        Metadata[key] = value;
        return this;
    }
}
