namespace NexusCore.Core.Common;

/// <summary>
/// Base class for aggregate roots in Domain-Driven Design.
/// Extends BaseEntity with domain event support.
/// </summary>
public abstract class AggregateRoot : BaseEntity
{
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
}
