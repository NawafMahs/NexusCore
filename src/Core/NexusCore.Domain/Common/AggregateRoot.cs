using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Common;

/// <summary>
/// Base class for aggregate roots in Domain-Driven Design.
/// Extends BaseEntity with domain event support.
/// </summary>
public abstract class AggregateRoot : BaseEntity
{
    private readonly List<DomainEvent> _domainEvents = new();

    /// <summary>
    /// Gets the collection of domain events raised by this aggregate.
    /// </summary>
    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="AggregateRoot"/> class
    /// with a new unique identifier generated automatically.
    /// </summary>
    protected AggregateRoot() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AggregateRoot"/> class
    /// with the specified unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier to assign to this aggregate.</param>
    protected AggregateRoot(Guid id) : base(id)
    {
    }

    /// <summary>
    /// Adds a domain event to this aggregate.
    /// </summary>
    /// <param name="domainEvent">The domain event to add.</param>
    protected void AddDomainEvent(DomainEvent domainEvent)
    {
        if (domainEvent == null)
            throw new ArgumentNullException(nameof(domainEvent));

        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Removes a domain event from this aggregate.
    /// </summary>
    /// <param name="domainEvent">The domain event to remove.</param>
    protected void RemoveDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Remove(domainEvent);
    }

    /// <summary>
    /// Clears all domain events from this aggregate.
    /// This is typically called after the events have been dispatched.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    /// <summary>
    /// Checks if this aggregate has any pending domain events.
    /// </summary>
    /// <returns>True if there are pending events; otherwise, false.</returns>
    public bool HasDomainEvents()
    {
        return _domainEvents.Any();
    }
}

