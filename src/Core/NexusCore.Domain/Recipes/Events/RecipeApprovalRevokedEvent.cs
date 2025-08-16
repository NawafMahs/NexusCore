using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Events;

/// <summary>
/// Event raised when recipe approval is revoked.
/// </summary>
public sealed class RecipeApprovalRevokedEvent : DomainEvent
{
    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The recipe name.
    /// </summary>
    public string RecipeName { get; }

    /// <summary>
    /// The reason for revoking approval.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// The version from which approval was revoked.
    /// </summary>
    public int RevokedFromVersion { get; }

    /// <summary>
    /// The new version after revocation (if version was incremented).
    /// </summary>
    public int? NewVersion { get; }

    /// <summary>
    /// Who was the previous approver.
    /// </summary>
    public string? PreviousApprover { get; }

    /// <summary>
    /// When it was previously approved.
    /// </summary>
    public DateTime? PreviousApprovalDate { get; }

    /// <summary>
    /// Whether this was an automatic revocation due to changes.
    /// </summary>
    public bool IsAutomatic { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeApprovalRevokedEvent"/> class.
    /// </summary>
    public RecipeApprovalRevokedEvent(
        Guid recipeId,
        string recipeCode,
        string recipeName,
        string reason,
        int revokedFromVersion,
        int? newVersion = null,
        string? previousApprover = null,
        DateTime? previousApprovalDate = null,
        bool isAutomatic = false)
        : base(recipeId, "Recipe")
    {
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RecipeName = recipeName ?? throw new ArgumentNullException(nameof(recipeName));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
        RevokedFromVersion = revokedFromVersion;
        NewVersion = newVersion;
        PreviousApprover = previousApprover;
        PreviousApprovalDate = previousApprovalDate;
        IsAutomatic = isAutomatic;
        
        AddMetadata("Reason", reason);
        AddMetadata("Automatic", isAutomatic);
        
        if (newVersion.HasValue)
        {
            AddMetadata("NewVersion", newVersion.Value);
        }
    }
}

