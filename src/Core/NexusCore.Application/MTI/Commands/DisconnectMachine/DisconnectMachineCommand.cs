using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.MTI.Commands.DisconnectMachine;

/// <summary>
/// Command to disconnect a machine from the system.
/// </summary>
public sealed class DisconnectMachineCommand : IRequest<Result>
{
    /// <summary>
    /// Initializes a new instance of <see cref="DisconnectMachineCommand"/>.
    /// </summary>
    /// <param name="machineId">The machine ID to disconnect.</param>
    public DisconnectMachineCommand(string machineId)
    {
        MachineId = machineId;
    }

    /// <summary>
    /// Gets the machine ID to disconnect.
    /// </summary>
    public string MachineId { get; }
}

