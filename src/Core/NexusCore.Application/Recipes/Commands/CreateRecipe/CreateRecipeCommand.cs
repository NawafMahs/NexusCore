using MediatR;
using NexusCore.Application.Recipes.Responses;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands.CreateRecipe;

/// <summary>
/// Command to create a new recipe.
/// </summary>
public sealed record CreateRecipeCommand : IRequest<Result<CreatedRecipeResponse>>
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
    /// Gets the heating temperature in Celsius.
    /// </summary>
    public decimal HeatingTemp { get; init; }

    /// <summary>
    /// Gets the cooling temperature in Celsius.
    /// </summary>
    public decimal CoolingTemp { get; init; }

    /// <summary>
    /// Gets the pouring temperature in Celsius.
    /// </summary>
    public decimal PouringTemp { get; init; }

    /// <summary>
    /// Gets the machine reference.
    /// </summary>
    public Guid MachineRef { get; init; }



    /// <summary>
    /// Gets the recipe description.
    /// </summary>
    public string? Description { get; init; }
}
