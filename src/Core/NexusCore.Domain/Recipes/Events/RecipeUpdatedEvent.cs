using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when a recipe is updated.
/// </summary>
public sealed class RecipeUpdatedEvent : DomainEvent
{
    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The field that was updated.
    /// </summary>
    public string FieldName { get; }

    /// <summary>
    /// The old value.
    /// </summary>
    public object? OldValue { get; }

    /// <summary>
    /// The new value.
    /// </summary>
    public object? NewValue { get; }

    /// <summary>
    /// The current version number.
    /// </summary>
    public int CurrentVersion { get; }

    /// <summary>
    /// Whether this update caused approval to be revoked.
    /// </summary>
    public bool ApprovalRevoked { get; }

    /// <summary>
    /// Who made the update.
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeUpdatedEvent"/> class.
    /// </summary>
    public RecipeUpdatedEvent(
        Guid recipeId,
        string recipeCode,
        string fieldName,
        object? oldValue,
        object? newValue,
        int currentVersion,
        bool approvalRevoked = false)
        : base(recipeId, "Recipe")
    {
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        FieldName = fieldName ?? throw new ArgumentNullException(nameof(fieldName));
        OldValue = oldValue;
        NewValue = newValue;
        CurrentVersion = currentVersion;
        ApprovalRevoked = approvalRevoked;
        
        AddMetadata("Field", fieldName);
        AddMetadata("Version", currentVersion);
        
        if (approvalRevoked)
        {
            AddMetadata("ApprovalRevoked", true);
        }
    }
}

