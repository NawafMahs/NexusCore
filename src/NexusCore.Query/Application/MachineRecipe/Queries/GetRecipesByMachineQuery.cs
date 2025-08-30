using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineRecipe;

namespace NexusCore.Query.Application.MachineRecipe.Queries;

/// <summary>
/// Query to get recipes by machine ID.
/// </summary>
public sealed class GetRecipesByMachineQuery : IRequest<Result<IEnumerable<MachineRecipeQueryModel>>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetRecipesByMachineQuery"/>.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    public GetRecipesByMachineQuery(string machineId)
    {
        MachineId = machineId;
    }

    /// <summary>
    /// Gets the machine ID.
    /// </summary>
    public string MachineId { get; }
}
