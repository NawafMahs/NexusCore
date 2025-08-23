using System;
using System.Collections.Generic;

namespace NexusCore.Dashboard.API.Models.Recipe;

/// <summary>
/// Represents a data transfer object for creating a recipe.
/// </summary>
public class CreateRecipeDto
{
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
    /// Gets or sets the temperature tolerance.
    /// </summary>
    public decimal TemperatureTolerance { get; set; }
    
    /// <summary>
    /// Gets or sets the mixer speed.
    /// </summary>
    public decimal MixerSpeed { get; set; }
    
    /// <summary>
    /// Gets or sets a value indicating whether the fountain is enabled.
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
    /// Gets or sets a value indicating whether the pedal is enabled.
    /// </summary>
    public bool PedalEnabled { get; set; }
    
    /// <summary>
    /// Gets or sets the pedal on timer seconds.
    /// </summary>
    public int PedalOnTimerSeconds { get; set; }
    
    /// <summary>
    /// Gets or sets the pedal piggy rotation value.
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
    /// Gets or sets the recipe version.
    /// </summary>
    public int Version { get; set; } = 1;
    
    /// <summary>
    /// Gets or sets a value indicating whether the recipe is active.
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Gets or sets the recipe steps.
    /// </summary>
    public IEnumerable<CreateRecipeStepDto> Steps { get; set; } = new List<CreateRecipeStepDto>();
}

/// <summary>
/// Represents a data transfer object for creating a recipe step.
/// </summary>
public class CreateRecipeStepDto
{
    /// <summary>
    /// Gets or sets the step number.
    /// </summary>
    public int StepNumber { get; set; }
    
    /// <summary>
    /// Gets or sets the step description.
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the step duration in minutes.
    /// </summary>
    public int DurationMinutes { get; set; }
    
    /// <summary>
    /// Gets or sets the step temperature.
    /// </summary>
    public decimal? TargetTemperature { get; set; }
    
    /// <summary>
    /// Gets or sets the step mixer speed.
    /// </summary>
    public decimal? MixerSpeed { get; set; }
}
