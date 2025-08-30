using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands.SendRecipeToMachine;

/// <summary>
/// Command to send a recipe to a machine.
/// </summary>
public sealed class SendRecipeToMachineCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the recipe ID to send.
    /// </summary>
    public Guid RecipeId { get; set; }

    /// <summary>
    /// Gets or sets the machine ID to send the recipe to.
    /// </summary>
    public string MachineId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets who initiated the command.
    /// </summary>
    public string InitiatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets optional comments about sending the recipe.
    /// </summary>
    public string? Comments { get; set; }
}