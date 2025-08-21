namespace NexusCore.Query.Abstractions;

/// <summary>
/// Represents a marker interface for all query models.
/// Query models are typically used in CQRS for read operations,
/// where they expose data without containing domain logic.
/// </summary>
public interface IQueryModel;


/// <summary>
/// Represents a query model with a strongly-typed identifier.
/// This is useful when dealing with projections or read models
/// that require unique identification.
/// </summary>
/// <typeparam name="TKey">
/// The type of the identifier (e.g., <see cref="Guid"/>, <see cref="int"/>, or <see cref="string"/>).
/// Must implement <see cref="IEquatable{T}"/>.
/// </typeparam>
public interface IQueryModel<out TKey> : IQueryModel where TKey : IEquatable<TKey>
{
    /// <summary>
    /// Gets the unique identifier of the query model.
    /// </summary>
    TKey Id { get; }
}
