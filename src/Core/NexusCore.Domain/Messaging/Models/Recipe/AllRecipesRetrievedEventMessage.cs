namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Response message from machine with all recipes data.
/// </summary>
public class AllRecipesRetrievedEventMessage : RecipeCommandMessage
{
    /// <summary>
    /// Gets or sets whether the recipes retrieval was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets any error message if retrieval failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the list of recipes if successful.
    /// </summary>
    public List<RecipeData> Recipes { get; set; } = new();

    /// <summary>
    /// Gets or sets the total count of recipes on the machine.
    /// </summary>
    public int TotalCount { get; set; }
}