using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands.ApproveRecipe;

/// <summary>
/// Command to approve a recipe.
/// </summary>
public sealed class ApproveRecipeCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the recipe ID to approve.
    /// </summary>
    public Guid RecipeId { get; set; }

    /// <summary>
    /// Gets or sets the name of the person approving the recipe.
    /// </summary>
    public string ApprovedBy { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets optional approval comments.
    /// </summary>
    public string? ApprovalComments { get; set; }
}

