using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when a recipe version is incremented.
/// </summary>
public sealed class RecipeVersionIncrementedEvent : DomainEvent
{
    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The previous version number.
    /// </summary>
    public int PreviousVersion { get; }

    /// <summary>
    /// The new version number.
    /// </summary>
    public int NewVersion { get; }

    /// <summary>
    /// The reason for version increment.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// What changed to cause the version increment.
    /// </summary>
    public List<string> Changes { get; }

    /// <summary>
    /// Whether approval was automatically revoked.
    /// </summary>
    public bool ApprovalRevoked { get; }

    /// <summary>
    /// Who triggered the version change.
    /// </summary>
    public string? ChangedBy { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeVersionIncrementedEvent"/> class.
    /// </summary>
    public RecipeVersionIncrementedEvent(
        Guid recipeId,
        string recipeCode,
        int previousVersion,
        int newVersion,
        string reason,
        bool approvalRevoked = true)
        : base(recipeId, "Recipe")
    {
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        PreviousVersion = previousVersion;
        NewVersion = newVersion;
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
        ApprovalRevoked = approvalRevoked;
        Changes = new List<string>();
        
        AddMetadata("PreviousVersion", previousVersion);
        AddMetadata("NewVersion", newVersion);
        AddMetadata("Reason", reason);
    }

    /// <summary>
    /// Adds a change description to the event.
    /// </summary>
    /// <param name="change">The change description.</param>
    /// <returns>The event for fluent configuration.</returns>
    public RecipeVersionIncrementedEvent AddChange(string change)
    {
        if (!string.IsNullOrWhiteSpace(change))
        {
            Changes.Add(change);
        }
        return this;
    }
}

