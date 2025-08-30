namespace NexusCore.Query.QueriesModel.MachineRecipe;

/// <summary>
/// Represents a machine recipe relationship result model.
/// This shows the execution relationship between machines and recipes.
/// </summary>
public record MachineRecipeQueryModel
{
    /// <summary>
    /// Gets the execution ID.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the machine reference.
    /// </summary>
    public Guid MachineRef { get; init; }

    /// <summary>
    /// Gets the recipe reference.
    /// </summary>
    public Guid RecipeRef { get; init; }

    /// <summary>
    /// Gets the machine serial number.
    /// </summary>
    public string MachineSerialNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the machine name.
    /// </summary>
    public string MachineName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the recipe name.
    /// </summary>
    public string RecipeName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the recipe code.
    /// </summary>
    public string RecipeCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets when the execution started.
    /// </summary>
    public DateTime StartTime { get; init; }

    /// <summary>
    /// Gets when the execution ended.
    /// </summary>
    public DateTime EndTime { get; init; }

    /// <summary>
    /// Gets whether the execution is currently active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets when the execution was created.
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Gets when the execution was last modified.
    /// </summary>
    public DateTime? LastModifiedAt { get; init; }
};
