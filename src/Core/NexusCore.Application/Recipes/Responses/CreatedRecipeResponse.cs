using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Responses;

/// <summary>
/// Response for successfully created recipe.
/// </summary>
/// <param name="Id">The unique identifier of the created recipe.</param>
public record CreatedRecipeResponse(Guid Id) : IResponse;