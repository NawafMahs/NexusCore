using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when company information is updated.
/// </summary>
public sealed class CompanyUpdatedEvent : DomainEvent
{
    /// <summary>
    /// The field that was updated.
    /// </summary>
    public string FieldName { get; }

    /// <summary>
    /// The old value before update.
    /// </summary>
    public string? OldValue { get; }

    /// <summary>
    /// The new value after update.
    /// </summary>
    public string? NewValue { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CompanyUpdatedEvent"/> class.
    /// </summary>
    /// <param name="companyId">The ID of the updated company.</param>
    /// <param name="fieldName">The name of the updated field.</param>
    /// <param name="oldValue">The old value.</param>
    /// <param name="newValue">The new value.</param>
    public CompanyUpdatedEvent(
        Guid companyId,
        string fieldName,
        string? oldValue,
        string? newValue)
        : base(companyId, "Company")
    {
        FieldName = fieldName ?? throw new ArgumentNullException(nameof(fieldName));
        OldValue = oldValue;
        NewValue = newValue;
    }
}

