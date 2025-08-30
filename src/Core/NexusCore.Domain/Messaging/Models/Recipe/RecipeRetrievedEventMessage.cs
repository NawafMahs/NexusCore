namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Response message from machine with recipe data.
/// </summary>
public class RecipeRetrievedEventMessage : RecipeCommandMessage
{
    /// <summary>
    /// Gets or sets whether the recipe retrieval was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets any error message if retrieval failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the recipe data if successful.
    /// </summary>
    public RecipeData? Recipe { get; set; }
}

/// <summary>
/// Recipe data returned from machine.
/// </summary>
public class RecipeData
{
    /// <summary>
    /// Gets or sets the recipe name.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the recipe code.
    /// </summary>
    public required string Code { get; set; }

    /// <summary>
    /// Gets or sets the recipe description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the heating temperature.
    /// </summary>
    public decimal HeatingTemperature { get; set; }

    /// <summary>
    /// Gets or sets the cooling temperature.
    /// </summary>
    public decimal CoolingTemperature { get; set; }

    /// <summary>
    /// Gets or sets the pouring temperature.
    /// </summary>
    public decimal PouringTemperature { get; set; }

    /// <summary>
    /// Gets or sets the tank temperature.
    /// </summary>
    public decimal TankTemperature { get; set; }

    /// <summary>
    /// Gets or sets the fountain temperature.
    /// </summary>
    public decimal FountainTemperature { get; set; }

    /// <summary>
    /// Gets or sets the mixer speed.
    /// </summary>
    public decimal MixerSpeed { get; set; }

    /// <summary>
    /// Gets or sets whether the fountain is enabled.
    /// </summary>
    public bool FountainEnabled { get; set; }

    /// <summary>
    /// Gets or sets whether the recipe is active on the machine.
    /// </summary>
    public bool IsActive { get; set; }
}