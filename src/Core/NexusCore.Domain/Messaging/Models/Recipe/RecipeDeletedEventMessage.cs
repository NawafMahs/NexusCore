namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Response message from machine after recipe deletion.
/// </summary>
public class RecipeDeletedEventMessage : RecipeCommandMessage
{
    /// <summary>
    /// Gets or sets whether the recipe deletion was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets any error message if deletion failed.
    /// </summary>
    public string? ErrorMessage { get; set; }
}