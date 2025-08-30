using NexusCore.Domain.Messaging.Models;

namespace NexusCore.Domain.Messaging.Models.Recipe;

/// <summary>
/// Base class for recipe command messages sent to machines.
/// </summary>
public abstract class RecipeCommandMessage : MachineMessage
{
    /// <summary>
    /// Gets or sets the recipe reference.
    /// </summary>
    public required Guid RecipeRef { get; set; }

    /// <summary>
    /// Gets or sets the machine reference this recipe belongs to.
    /// </summary>
    public required Guid MachineRef { get; set; }

    /// <summary>
    /// Gets or sets the user who initiated the command.
    /// </summary>
    public required string InitiatedBy { get; set; }

    /// <summary>
    /// Gets or sets the command type.
    /// </summary>
    public required string CommandType { get; set; }
}