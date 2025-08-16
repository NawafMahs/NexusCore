using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Exceptions;

/// <summary>
/// Exception thrown when attempting to use an unapproved recipe.
/// </summary>
public sealed class RecipeNotApprovedException : DomainException
{
    /// <summary>
    /// The recipe ID.
    /// </summary>
    public Guid RecipeId { get; }

    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The recipe name.
    /// </summary>
    public string RecipeName { get; }

    /// <summary>
    /// The current version.
    /// </summary>
    public int Version { get; }

    /// <summary>
    /// Whether the recipe is active.
    /// </summary>
    public bool IsActive { get; }

    /// <summary>
    /// The attempted operation.
    /// </summary>
    public string AttemptedOperation { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeNotApprovedException"/> class.
    /// </summary>
    public RecipeNotApprovedException(
        Guid recipeId,
        string recipeCode,
        string recipeName,
        int version,
        bool isActive,
        string attemptedOperation)
        : base(
            GetMessage(recipeCode, recipeName, attemptedOperation, isActive),
            "RECIPE_NOT_APPROVED")
    {
        RecipeId = recipeId;
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RecipeName = recipeName ?? throw new ArgumentNullException(nameof(recipeName));
        Version = version;
        IsActive = isActive;
        AttemptedOperation = attemptedOperation ?? throw new ArgumentNullException(nameof(attemptedOperation));
        
        WithDetail("RecipeId", recipeId)
            .WithDetail("RecipeCode", recipeCode)
            .WithDetail("RecipeName", recipeName)
            .WithDetail("Version", version)
            .WithDetail("IsActive", isActive)
            .WithDetail("Operation", attemptedOperation);
    }

    private static string GetMessage(string code, string name, string operation, bool isActive)
    {
        var status = isActive ? "active but not approved" : "inactive";
        return $"Cannot perform '{operation}' with recipe '{code} - {name}' because it is {status}. " +
               "Only active and approved recipes can be used for production.";
    }
}

