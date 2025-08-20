namespace NexusCore.Application.Common.Interfaces;

/// <summary>
/// Interface for machine messaging service.
/// </summary>
public interface IMachineMessagingService
{
    /// <summary>
    /// Sends a command to a machine.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="command">The command to send.</param>
    /// <param name="parameters">The command parameters.</param>
    /// <param name="initiatedBy">Who initiated the command.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task SendCommandAsync(string machineId, string command, Dictionary<string, object> parameters, string initiatedBy);
}
