using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Messaging.Models.Recipe;

namespace NexusCore.Application.Recipes.Responses;

/// <summary>
/// Response containing recipe data.
/// </summary>
public sealed record RecipeResponse : IResponse
{
    /// <summary>
    /// Gets the recipe ID.
    /// </summary>
    public Guid Id { get; init; }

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
    /// Gets the machine reference.
    /// </summary>
    public Guid MachineRef { get; init; }

    /// <summary>
    /// Gets the heating temperature in Celsius.
    /// </summary>
    public decimal HeatingTemperature { get; init; }

    /// <summary>
    /// Gets the cooling temperature in Celsius.
    /// </summary>
    public decimal CoolingTemperature { get; init; }

    /// <summary>
    /// Gets the pouring temperature in Celsius.
    /// </summary>
    public decimal PouringTemperature { get; init; }

    /// <summary>
    /// Gets the tank temperature.
    /// </summary>
    public decimal TankTemperature { get; init; }

    /// <summary>
    /// Gets the fountain temperature.
    /// </summary>
    public decimal FountainTemperature { get; init; }

    /// <summary>
    /// Gets the mixer speed.
    /// </summary>
    public decimal MixerSpeed { get; init; }

    /// <summary>
    /// Gets whether the fountain is enabled.
    /// </summary>
    public bool FountainEnabled { get; init; }

    /// <summary>
    /// Gets the mold heater temperature.
    /// </summary>
    public decimal MoldHeaterTemperature { get; init; }

    /// <summary>
    /// Gets the vibration intensity.
    /// </summary>
    public decimal VibrationIntensity { get; init; }

    /// <summary>
    /// Gets the vibration heater temperature.
    /// </summary>
    public decimal VibrationHeaterTemperature { get; init; }

    /// <summary>
    /// Gets whether the pedal is enabled.
    /// </summary>
    public bool PedalEnabled { get; init; }

    /// <summary>
    /// Gets the pedal on timer in seconds.
    /// </summary>
    public int PedalOnTimerSeconds { get; init; }

    /// <summary>
    /// Gets the pedal piggy rotation.
    /// </summary>
    public decimal PedalPiggyRotation { get; init; }

    /// <summary>
    /// Gets the heating goal temperature.
    /// </summary>
    public decimal HeatingGoal { get; init; }

    /// <summary>
    /// Gets the cooling goal temperature.
    /// </summary>
    public decimal CoolingGoal { get; init; }

    /// <summary>
    /// Gets the pouring goal temperature.
    /// </summary>
    public decimal PouringGoal { get; init; }

    /// <summary>
    /// Gets the estimated cycle time in minutes.
    /// </summary>
    public int EstimatedCycleTimeMinutes { get; init; }

    /// <summary>
    /// Gets the recipe version.
    /// </summary>
    public int Version { get; init; }

    /// <summary>
    /// Gets whether the recipe is active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets whether the recipe is approved.
    /// </summary>
    public bool IsApproved { get; init; }

    /// <summary>
    /// Gets when the recipe was created.
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Gets when the recipe was last modified.
    /// </summary>
    public DateTime? LastModifiedAt { get; init; }

    /// <summary>
    /// Gets who approved the recipe.
    /// </summary>
    public string? ApprovedBy { get; init; }

    /// <summary>
    /// Gets when the recipe was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeResponse"/> class from a Recipe entity.
    /// </summary>
    /// <param name="recipe">The recipe entity.</param>
    public RecipeResponse(Recipe recipe)
    {
        Id = recipe.Id;
        Name = recipe.Name;
        Code = recipe.Code;
        Description = recipe.Description;
        MachineRef = recipe.MachineRef;
        HeatingTemperature = recipe.HeatingTemperature;
        CoolingTemperature = recipe.CoolingTemperature;
        PouringTemperature = recipe.PouringTemperature;
        TankTemperature = recipe.TankTemperature;
        FountainTemperature = recipe.FountainTemperature;
        MixerSpeed = recipe.MixerSpeed;
        FountainEnabled = recipe.FountainEnabled;
        MoldHeaterTemperature = recipe.MoldHeaterTemperature;
        VibrationIntensity = recipe.VibrationIntensity;
        VibrationHeaterTemperature = recipe.VibrationHeaterTemperature;
        PedalEnabled = recipe.PedalEnabled;
        PedalOnTimerSeconds = recipe.PedalOnTimerSeconds;
        PedalPiggyRotation = recipe.PedalPiggyRotation;
        HeatingGoal = recipe.HeatingGoal;
        CoolingGoal = recipe.CoolingGoal;
        PouringGoal = recipe.PouringGoal;
        EstimatedCycleTimeMinutes = recipe.EstimatedCycleTimeMinutes;
        Version = recipe.Version;
        IsActive = recipe.IsActive;
        IsApproved = recipe.IsApproved;
        CreatedAt = recipe.CreatedAt;
        LastModifiedAt = recipe.LastModifiedAt;
        ApprovedBy = recipe.ApprovedBy;
        ApprovedAt = recipe.ApprovedAt;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeResponse"/> class from a message model.
    /// </summary>
    /// <param name="messageRecipe">The message recipe model.</param>
    public RecipeResponse(RecipeData messageRecipe)
    {
        Id = Guid.Empty; // Message model doesn't have ID
        Name = messageRecipe.Name;
        Code = messageRecipe.Code;
        Description = messageRecipe.Description;
        MachineRef = Guid.Empty; // Message model doesn't have MachineRef
        HeatingTemperature = messageRecipe.HeatingTemperature;
        CoolingTemperature = messageRecipe.CoolingTemperature;
        PouringTemperature = messageRecipe.PouringTemperature;
        TankTemperature = messageRecipe.TankTemperature;
        FountainTemperature = messageRecipe.FountainTemperature;
        MixerSpeed = messageRecipe.MixerSpeed;
        FountainEnabled = messageRecipe.FountainEnabled;
        MoldHeaterTemperature = 0; // Not in message model
        VibrationIntensity = 0; // Not in message model
        VibrationHeaterTemperature = 0; // Not in message model
        PedalEnabled = false; // Not in message model
        PedalOnTimerSeconds = 0; // Not in message model
        PedalPiggyRotation = 0; // Not in message model
        HeatingGoal = 0; // Not in message model
        CoolingGoal = 0; // Not in message model
        PouringGoal = 0; // Not in message model
        EstimatedCycleTimeMinutes = 0; // Not in message model
        Version = 0; // Not in message model
        IsActive = messageRecipe.IsActive;
        IsApproved = false; // Not in message model
        CreatedAt = DateTime.UtcNow; // Default value
        LastModifiedAt = null;
        ApprovedBy = null;
        ApprovedAt = null;
    }
}