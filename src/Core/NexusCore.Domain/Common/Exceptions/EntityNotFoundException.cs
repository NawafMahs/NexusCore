using NexusCore.Domain.Common;

namespace NexusCore.Domain.Common.Exceptions;

/// <summary>
/// Exception thrown when a requested entity is not found.
/// </summary>
public sealed class EntityNotFoundException : DomainException
{
    /// <summary>
    /// The type of entity that was not found.
    /// </summary>
    public string EntityType { get; }

    /// <summary>
    /// The ID that was searched for.
    /// </summary>
    public Guid? SearchedId { get; }

    /// <summary>
    /// The search criteria used.
    /// </summary>
    public string? SearchCriteria { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityNotFoundException"/> class for ID-based search.
    /// </summary>
    /// <param name="entityType">The type of entity.</param>
    /// <param name="id">The ID that was not found.</param>
    public EntityNotFoundException(string entityType, Guid id)
        : base(
            $"{entityType} with ID '{id}' was not found.",
            $"{entityType.ToUpper()}_NOT_FOUND")
    {
        EntityType = entityType ?? throw new ArgumentNullException(nameof(entityType));
        SearchedId = id;
        
        WithDetail("EntityType", entityType)
            .WithDetail("SearchedId", id);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityNotFoundException"/> class for criteria-based search.
    /// </summary>
    /// <param name="entityType">The type of entity.</param>
    /// <param name="searchCriteria">The search criteria used.</param>
    public EntityNotFoundException(string entityType, string searchCriteria)
        : base(
            $"{entityType} not found using criteria: {searchCriteria}",
            $"{entityType.ToUpper()}_NOT_FOUND")
    {
        EntityType = entityType ?? throw new ArgumentNullException(nameof(entityType));
        SearchCriteria = searchCriteria ?? throw new ArgumentNullException(nameof(searchCriteria));
        
        WithDetail("EntityType", entityType)
            .WithDetail("SearchCriteria", searchCriteria);
    }

    /// <summary>
    /// Creates an exception for a Machine not found.
    /// </summary>
    public static EntityNotFoundException Machine(Guid id) => new("Machine", id);

    /// <summary>
    /// Creates an exception for a Recipe not found.
    /// </summary>
    public static EntityNotFoundException Recipe(Guid id) => new("Recipe", id);

    /// <summary>
    /// Creates an exception for a Sensor not found.
    /// </summary>
    public static EntityNotFoundException Sensor(Guid id) => new("Sensor", id);

    /// <summary>
    /// Creates an exception for a Company not found.
    /// </summary>
    public static EntityNotFoundException Company(Guid id) => new("Company", id);

    /// <summary>
    /// Creates an exception for a Branch not found.
    /// </summary>
    public static EntityNotFoundException Branch(Guid id) => new("Branch", id);
}

