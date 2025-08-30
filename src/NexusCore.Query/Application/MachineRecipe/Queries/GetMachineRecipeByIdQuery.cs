using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineRecipe;

namespace NexusCore.Query.Application.MachineRecipe.Queries;

/// <summary>
/// Query to get a machine recipe by its ID.
/// </summary>
public sealed class GetMachineRecipeByIdQuery : IRequest<Result<MachineRecipeQueryModel>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetMachineRecipeByIdQuery"/>.
    /// </summary>
    /// <param name="id">The machine recipe ID.</param>
    public GetMachineRecipeByIdQuery(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// Gets the machine recipe ID.
    /// </summary>
    public Guid Id { get; }
}
