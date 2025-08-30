using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineTelemetry;

namespace NexusCore.Query.Application.MachineTelemetry.Queries;

/// <summary>
/// Query to get the latest telemetry by machine ID.
/// </summary>
public sealed class GetLatestTelemetryByMachineQuery : IRequest<Result<MachineTelemetryQueryModel>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetLatestTelemetryByMachineQuery"/>.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    public GetLatestTelemetryByMachineQuery(string machineId)
    {
        MachineId = machineId;
    }

    /// <summary>
    /// Gets the machine ID.
    /// </summary>
    public string MachineId { get; }
}
