using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands.CreateRecipe;

/// <summary>
/// Command to create a new chocolate tempering recipe.
/// </summary>
public sealed record CreateRecipeCommand : ICommand<Result<Guid>>
{
    /// <summary>
    /// Gets the recipe name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the recipe code.
    /// </summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// Gets the recipe description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the tank temperature in Celsius.
    /// </summary>
    public decimal TankTemperature { get; init; }

    /// <summary>
    /// Gets the fountain temperature in Celsius.
    /// </summary>
    public decimal FountainTemperature { get; init; }

    /// <summary>
    /// Gets the mixer speed (0-100%).
    /// </summary>
    public decimal MixerSpeed { get; init; }

    /// <summary>
    /// Gets whether the fountain is enabled.
    /// </summary>
    public bool FountainEnabled { get; init; } = true;

    /// <summary>
    /// Gets the mold heater temperature in Celsius.
    /// </summary>
    public decimal MoldHeaterTemperature { get; init; }

    /// <summary>
    /// Gets the vibration intensity (0-100%).
    /// </summary>
    public decimal VibrationIntensity { get; init; }

    /// <summary>
    /// Gets the vibration heater temperature in Celsius.
    /// </summary>
    public decimal VibrationHeaterTemperature { get; init; }

    /// <summary>
    /// Gets whether the pedal is enabled.
    /// </summary>
    public bool PedalEnabled { get; init; }

    /// <summary>
    /// Gets the pedal on timer duration in seconds.
    /// </summary>
    public int PedalOnTimerSeconds { get; init; } = 5;

    /// <summary>
    /// Gets the pedal piggyback rotation setting.
    /// </summary>
    public decimal PedalPiggyRotation { get; init; }

    /// <summary>
    /// Gets the heating goal temperature in Celsius.
    /// </summary>
    public decimal HeatingGoal { get; init; }

    /// <summary>
    /// Gets the cooling goal temperature in Celsius.
    /// </summary>
    public decimal CoolingGoal { get; init; }

    /// <summary>
    /// Gets the pouring goal temperature in Celsius.
    /// </summary>
    public decimal PouringGoal { get; init; }

    /// <summary>
    /// Gets the estimated cycle time in minutes.
    /// </summary>
    public int EstimatedCycleTimeMinutes { get; init; } = 45;
}
