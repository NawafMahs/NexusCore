using NexusCore.Domain.Common;

namespace NexusCore.Domain.Common.Exceptions;

/// <summary>
/// Exception thrown when a concurrency conflict is detected.
/// </summary>
public sealed class ConcurrencyException : DomainException
{
    /// <summary>
    /// The type of entity that had the conflict.
    /// </summary>
    public string EntityType { get; }

    /// <summary>
    /// The ID of the entity.
    /// </summary>
    public Guid EntityId { get; }

    /// <summary>
    /// The expected version or timestamp.
    /// </summary>
    public string? ExpectedVersion { get; }

    /// <summary>
    /// The actual version or timestamp.
    /// </summary>
    public string? ActualVersion { get; }

    /// <summary>
    /// The operation that was attempted.
    /// </summary>
    public string AttemptedOperation { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConcurrencyException"/> class.
    /// </summary>
    public ConcurrencyException(
        string entityType,
        Guid entityId,
        string attemptedOperation,
        string? expectedVersion = null,
        string? actualVersion = null)
        : base(
            GetMessage(entityType, entityId, attemptedOperation),
            "CONCURRENCY_CONFLICT")
    {
        EntityType = entityType ?? throw new ArgumentNullException(nameof(entityType));
        EntityId = entityId;
        AttemptedOperation = attemptedOperation ?? throw new ArgumentNullException(nameof(attemptedOperation));
        ExpectedVersion = expectedVersion;
        ActualVersion = actualVersion;
        
        WithDetail("EntityType", entityType)
            .WithDetail("EntityId", entityId)
            .WithDetail("Operation", attemptedOperation);
        
        if (!string.IsNullOrEmpty(expectedVersion))
        {
            WithDetail("ExpectedVersion", expectedVersion);
        }
        
        if (!string.IsNullOrEmpty(actualVersion))
        {
            WithDetail("ActualVersion", actualVersion);
        }
    }

    private static string GetMessage(string entityType, Guid entityId, string operation)
    {
        return $"Concurrency conflict detected for {entityType} '{entityId}' during '{operation}'. " +
               "The entity has been modified by another user or process. Please refresh and try again.";
    }

    /// <summary>
    /// Creates a concurrency exception with version information.
    /// </summary>
    public static ConcurrencyException WithVersions(
        string entityType,
        Guid entityId,
        string attemptedOperation,
        int expectedVersion,
        int actualVersion)
    {
        return new ConcurrencyException(
            entityType,
            entityId,
            attemptedOperation,
            expectedVersion.ToString(),
            actualVersion.ToString());
    }

    /// <summary>
    /// Creates a concurrency exception with timestamp information.
    /// </summary>
    public static ConcurrencyException WithTimestamps(
        string entityType,
        Guid entityId,
        string attemptedOperation,
        DateTime expectedTimestamp,
        DateTime actualTimestamp)
    {
        return new ConcurrencyException(
            entityType,
            entityId,
            attemptedOperation,
            expectedTimestamp.ToString("O"),
            actualTimestamp.ToString("O"));
    }
}

