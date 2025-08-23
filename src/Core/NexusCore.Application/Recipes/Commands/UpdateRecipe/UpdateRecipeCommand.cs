using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands.UpdateRecipe;

/// <summary>
/// Command to update a recipe.
/// </summary>
public sealed class UpdateRecipeCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the recipe ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the recipe name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the recipe code.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the recipe description.
    /// </summary>
    public string? Description { get; set; }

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
}

