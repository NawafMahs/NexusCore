using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineTelemetry;

namespace NexusCore.Query.Application.MachineTelemetry.Queries;

/// <summary>
/// Query to get telemetry by machine ID.
/// </summary>
public sealed class GetTelemetryByMachineQuery : IRequest<Result<IEnumerable<MachineTelemetryQueryModel>>>
{
    /// <summary>
    /// Initializes a new instance of <see cref="GetTelemetryByMachineQuery"/>.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    public GetTelemetryByMachineQuery(string machineId)
    {
        MachineId = machineId;
    }

    /// <summary>
    /// Gets the machine ID.
    /// </summary>
    public string MachineId { get; }
}
