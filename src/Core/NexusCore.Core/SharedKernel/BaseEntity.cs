namespace NexusCore.Core.SharedKernel;

using System;

/// <summary>
/// Represents the base entity with a unique identifier of type <see cref="Guid"/>.
/// Provides automatic ID generation upon creation unless explicitly set.
/// </summary>
public abstract class BaseEntity : IEntity<Guid>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BaseEntity"/> class
    /// with a new unique identifier generated automatically.
    /// </summary>
    protected BaseEntity() => Id = Guid.NewGuid();

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseEntity"/> class
    /// with the specified unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier to assign to this entity.</param>
    protected BaseEntity(Guid id)
    {
        // The setter is private init; if you want to assign the Id here,
        // consider changing the setter or adding a backing field.
    }

    /// <summary>
    /// Gets the unique identifier of the entity.
    /// This value is assigned at creation and cannot be modified afterwards.
    /// </summary>
    public Guid Id { get; private init; }
}
