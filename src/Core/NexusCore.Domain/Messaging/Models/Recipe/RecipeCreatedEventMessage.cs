namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Response message from machine after recipe creation.
/// </summary>
public class RecipeCreatedEventMessage : RecipeCommandMessage
{
    /// <summary>
    /// Gets or sets whether the recipe creation was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets any error message if creation failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the machine-generated recipe identifier.
    /// </summary>
    public string? MachineRecipeId { get; set; }

    /// <summary>
    /// Gets or sets additional validation messages from the machine.
    /// </summary>
    public List<string> ValidationMessages { get; set; } = new();
}