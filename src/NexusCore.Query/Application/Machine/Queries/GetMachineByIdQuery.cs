using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.Machine;

namespace NexusCore.Query.Application.Machine.Queries;

/// <summary>
/// Query to get a machine by its ID.
/// </summary>
public sealed class GetMachineByIdQuery : IRequest<Result<MachineQueryModel>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetMachineByIdQuery"/>.
    /// </summary>
    /// <param name="id">The machine ID.</param>
    public GetMachineByIdQuery(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// Gets the machine ID.
    /// </summary>
    public Guid Id { get; }
}

