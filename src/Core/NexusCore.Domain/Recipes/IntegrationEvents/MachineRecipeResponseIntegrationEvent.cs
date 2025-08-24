using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.IntegrationEvents;

/// <summary>
/// Integration event for machine recipe responses.
/// </summary>
public sealed class MachineRecipeResponseIntegrationEvent : IntegrationEvent
{
    public string MachineSerialNumber { get; }
    public new string CorrelationId { get; }
    public List<MachineRecipeDto> Recipes { get; }

    public MachineRecipeResponseIntegrationEvent(
        string machineSerialNumber,
        string correlationId,
        List<MachineRecipeDto> recipes)
        : base(Guid.NewGuid(), "MachineRecipeResponse", "Machine")
    {
        MachineSerialNumber = machineSerialNumber;
        CorrelationId = correlationId;
        Recipes = recipes;
        
        SetCorrelationId(Guid.Parse(correlationId));
        AddMetadata("MachineSerialNumber", machineSerialNumber);
        AddMetadata("RecipeCount", recipes.Count);
    }
}

/// <summary>
/// DTO representing a recipe as stored on a machine.
/// </summary>
public sealed class MachineRecipeDto
{
    /// <summary>
    /// The recipe ID on the machine.
    /// </summary>
    public string MachineRecipeId { get; set; } = string.Empty;

    /// <summary>
    /// The recipe name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The recipe code.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// The recipe description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Tank temperature setting.
    /// </summary>
    public decimal TankTemperature { get; set; }

    /// <summary>
    /// Fountain temperature setting.
    /// </summary>
    public decimal FountainTemperature { get; set; }

    /// <summary>
    /// Heating goal temperature.
    /// </summary>
    public decimal HeatingGoal { get; set; }

    /// <summary>
    /// Cooling goal temperature.
    /// </summary>
    public decimal CoolingGoal { get; set; }

    /// <summary>
    /// Pouring goal temperature.
    /// </summary>
    public decimal PouringGoal { get; set; }

    /// <summary>
    /// Mixer speed setting.
    /// </summary>
    public decimal MixerSpeed { get; set; }

    /// <summary>
    /// Vibration intensity setting.
    /// </summary>
    public decimal VibrationIntensity { get; set; }

    /// <summary>
    /// Whether the recipe is active on the machine.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// The recipe version on the machine.
    /// </summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// When the recipe was created on the machine.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the recipe was last modified on the machine.
    /// </summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>
    /// The corresponding NexusCore recipe ID if it exists.
    /// </summary>
    public Guid? NexusCoreRecipeId { get; set; }

    /// <summary>
    /// Whether this recipe exists in the NexusCore database.
    /// </summary>
    public bool ExistsInNexusCore => NexusCoreRecipeId.HasValue;
}
