namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Message sent to machine to request a specific recipe.
/// </summary>
public class GetRecipeEventMessage : RecipeCommandMessage
{
    /// <summary>
    /// Gets or sets the recipe code for additional identification.
    /// </summary>
    public required string Code { get; set; }
}