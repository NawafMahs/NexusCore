namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Message sent to machine to update an existing recipe.
/// </summary>
public class UpdateRecipeEventMessage : RecipeCommandMessage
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
    /// Gets or sets the heating temperature in Celsius.
    /// </summary>
    public decimal HeatingTemperature { get; set; }

    /// <summary>
    /// Gets or sets the cooling temperature in Celsius.
    /// </summary>
    public decimal CoolingTemperature { get; set; }

    /// <summary>
    /// Gets or sets the pouring temperature in Celsius.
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
    /// Gets or sets the mold heater temperature.
    /// </summary>
    public decimal MoldHeaterTemperature { get; set; }

    /// <summary>
    /// Gets or sets the vibration intensity.
    /// </summary>
    public decimal VibrationIntensity { get; set; }

    /// <summary>
    /// Gets or sets the vibration heater temperature.
    /// </summary>
    public decimal VibrationHeaterTemperature { get; set; }

    /// <summary>
    /// Gets or sets whether the pedal is enabled.
    /// </summary>
    public bool PedalEnabled { get; set; }

    /// <summary>
    /// Gets or sets the pedal on timer in seconds.
    /// </summary>
    public int PedalOnTimerSeconds { get; set; }

    /// <summary>
    /// Gets or sets the pedal piggy rotation.
    /// </summary>
    public decimal PedalPiggyRotation { get; set; }

    /// <summary>
    /// Gets or sets the heating goal temperature.
    /// </summary>
    public decimal HeatingGoal { get; set; }

    /// <summary>
    /// Gets or sets the cooling goal temperature.
    /// </summary>
    public decimal CoolingGoal { get; set; }

    /// <summary>
    /// Gets or sets the pouring goal temperature.
    /// </summary>
    public decimal PouringGoal { get; set; }

    /// <summary>
    /// Gets or sets the estimated cycle time in minutes.
    /// </summary>
    public int EstimatedCycleTimeMinutes { get; set; }

    /// <summary>
    /// Gets or sets whether the recipe is active.
    /// </summary>
    public bool IsActive { get; set; }
}