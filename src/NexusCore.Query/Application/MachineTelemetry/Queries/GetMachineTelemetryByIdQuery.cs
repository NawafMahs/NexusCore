using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineTelemetry;

namespace NexusCore.Query.Application.MachineTelemetry.Queries;

/// <summary>
/// Query to get machine telemetry by its ID.
/// </summary>
public sealed class GetMachineTelemetryByIdQuery : IRequest<Result<MachineTelemetryQueryModel>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetMachineTelemetryByIdQuery"/>.
    /// </summary>
    /// <param name="id">The machine telemetry ID.</param>
    public GetMachineTelemetryByIdQuery(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// Gets the machine telemetry ID.
    /// </summary>
    public Guid Id { get; }
}
