using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineType;

namespace NexusCore.Query.Application.MachineType.Queries;

/// <summary>
/// Query to get a machine type by its ID.
/// </summary>
public sealed class GetMachineTypeByIdQuery : IRequest<Result<MachineTypeQueryModel>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetMachineTypeByIdQuery"/>.
    /// </summary>
    /// <param name="id">The machine type ID.</param>
    public GetMachineTypeByIdQuery(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// Gets the machine type ID.
    /// </summary>
    public Guid Id { get; }
}


