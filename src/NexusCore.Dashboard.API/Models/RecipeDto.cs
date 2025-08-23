using System;
using System.Collections.Generic;

namespace NexusCore.Dashboard.API.Models;

/// <summary>
/// Represents a recipe data transfer object.
/// </summary>
public class RecipeDto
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
    /// Gets or sets a value indicating whether the pedal piggy rotation is enabled.
    /// </summary>
    public bool PedalPiggyRotation { get; set; }
    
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
    public string Version { get; set; } = "1.0";
    
    /// <summary>
    /// Gets or sets a value indicating whether the recipe is active.
    /// </summary>
    public bool IsActive { get; set; }
    
    /// <summary>
    /// Gets or sets a value indicating whether the recipe is approved.
    /// </summary>
    public bool IsApproved { get; set; }
    
    /// <summary>
    /// Gets or sets the creation date.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Gets or sets the last modification date.
    /// </summary>
    public DateTime? LastModifiedAt { get; set; }
    
    /// <summary>
    /// Gets or sets the user who approved the recipe.
    /// </summary>
    public string? ApprovedBy { get; set; }
    
    /// <summary>
    /// Gets or sets the approval date.
    /// </summary>
    public DateTime? ApprovedAt { get; set; }
    
    /// <summary>
    /// Gets or sets the recipe steps.
    /// </summary>
    public IEnumerable<RecipeStepDto> Steps { get; set; } = new List<RecipeStepDto>();
}

/// <summary>
/// Represents a recipe step data transfer object.
/// </summary>
public class RecipeStepDto
{
    /// <summary>
    /// Gets or sets the step ID.
    /// </summary>
    public Guid Id { get; set; }
    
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
