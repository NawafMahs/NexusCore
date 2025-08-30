namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Response message from machine after recipe update.
/// </summary>
public class RecipeUpdatedEventMessage : RecipeCommandMessage
{
    /// <summary>
    /// Gets or sets whether the recipe update was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets any error message if update failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets additional validation messages from the machine.
    /// </summary>
    public List<string> ValidationMessages { get; set; } = new();
}