using NexusCore.Core.Common;
using NexusCore.Core.MTI;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Common.Interfaces;

/// <summary>
/// Interface for MTI (Machine Tool Interface) communication service.
/// </summary>
public interface IMTIService
{
    /// <summary>
    /// Connects to a machine using the specified connection parameters.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="connectionParams">The connection parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A result indicating success or failure.</returns>
    Task<Result> ConnectAsync(string machineId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Disconnects from a machine.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A result indicating success or failure.</returns>
    Task<Result> DisconnectAsync(string machineId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the connection status of a machine.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <returns>The connection status.</returns>
    MTIConnectionStatus GetConnectionStatus(string machineId);
}

