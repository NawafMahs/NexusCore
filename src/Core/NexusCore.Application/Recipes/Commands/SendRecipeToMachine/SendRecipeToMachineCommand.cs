using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Common;

namespace NexusCore.Application.Recipes.Commands.SendRecipeToMachine;

/// <summary>
/// Command to send a recipe to a machine.
/// </summary>
public sealed record SendRecipeToMachineCommand : ICommand
{
    /// <summary>
    /// Gets the recipe ID.
    /// </summary>
    public Guid RecipeId { get; init; }

    /// <summary>
    /// Gets the machine ID.
    /// </summary>
    public string MachineId { get; init; } = string.Empty;

    /// <summary>
    /// Gets who initiated the command.
    /// </summary>
    public string InitiatedBy { get; init; } = string.Empty;
}
