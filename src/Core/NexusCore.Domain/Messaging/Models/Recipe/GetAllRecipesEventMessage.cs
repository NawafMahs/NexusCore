namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Message sent to machine to request all recipes.
/// </summary>
public class GetAllRecipesEventMessage : RecipeCommandMessage
{
    /// <summary>
    /// Gets or sets whether to return only active recipes.
    /// </summary>
    public bool ActiveOnly { get; set; } = false;
}