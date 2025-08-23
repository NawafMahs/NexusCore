using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Commands.UpdateRecipePartial;

/// <summary>
/// Command to partially update a recipe.
/// </summary>
public sealed class UpdateRecipePartialCommand : IRequest<Result>
{
    /// <summary>
    /// Gets or sets the recipe ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the recipe name (optional).
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the recipe description (optional).
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the tank temperature (optional).
    /// </summary>
    public decimal? TankTemperature { get; set; }

    /// <summary>
    /// Gets or sets the fountain temperature (optional).
    /// </summary>
    public decimal? FountainTemperature { get; set; }

    /// <summary>
    /// Gets or sets the mixer speed (optional).
    /// </summary>
    public decimal? MixerSpeed { get; set; }

    /// <summary>
    /// Gets or sets whether the fountain is enabled (optional).
    /// </summary>
    public bool? FountainEnabled { get; set; }

    /// <summary>
    /// Gets or sets whether the recipe is active (optional).
    /// </summary>
    public bool? IsActive { get; set; }
}

