namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Message sent to machine to delete a recipe.
/// </summary>
public class DeleteRecipeEventMessage : RecipeCommandMessage
{
    /// <summary>
    /// Gets or sets the recipe code for additional identification.
    /// </summary>
    public required string Code { get; set; }
}