using NexusCore.Core.Common;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Common.Interfaces;

/// <summary>
/// Service interface for validating machine connectivity status.
/// Abstracts the underlying communication protocol (RabbitMQ, TCP, etc.).
/// </summary>
public interface IMachineConnectivityService
{
    /// <summary>
    /// Checks if a machine is currently connected and responsive.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if machine is connected and responsive, false otherwise.</returns>
    Task<Result<bool>> IsMachineConnectedAsync(string machineId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the current connectivity status of a machine.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Detailed connectivity status information.</returns>
    Task<Result<MachineConnectivityStatus>> GetMachineConnectivityStatusAsync(string machineId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tests machine responsiveness with a ping operation.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="timeoutMs">Timeout in milliseconds.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ping result with response time and status.</returns>
    Task<Result<MachinePingResult>> PingMachineAsync(string machineId, int timeoutMs = 3000, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets connectivity status for multiple machines.
    /// </summary>
    /// <param name="machineIds">The machine identifiers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Connectivity status for each machine.</returns>
    Task<Result<IEnumerable<MachineConnectivityStatus>>> GetMultipleMachineConnectivityStatusAsync(IEnumerable<string> machineIds, CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents the connectivity status of a machine.
/// </summary>
public sealed record MachineConnectivityStatus
{
    /// <summary>
    /// Machine identifier.
    /// </summary>
    public string MachineId { get; init; } = string.Empty;

    /// <summary>
    /// Whether the machine is currently connected.
    /// </summary>
    public bool IsConnected { get; init; }

    /// <summary>
    /// Current connection status.
    /// </summary>
    public ConnectionStatus Status { get; init; }

    /// <summary>
    /// Last successful connection timestamp.
    /// </summary>
    public DateTime? LastConnectedAt { get; init; }

    /// <summary>
    /// Last ping response time in milliseconds.
    /// </summary>
    public long? LastPingResponseTimeMs { get; init; }

    /// <summary>
    /// Additional status information.
    /// </summary>
    public string? StatusDetails { get; init; }
}

/// <summary>
/// Represents the result of a machine ping operation.
/// </summary>
public sealed record MachinePingResult
{
    /// <summary>
    /// Whether the machine responded to the ping.
    /// </summary>
    public bool IsResponsive { get; init; }

    /// <summary>
    /// Response time in milliseconds.
    /// </summary>
    public long ResponseTimeMs { get; init; }

    /// <summary>
    /// Timestamp when the ping was performed.
    /// </summary>
    public DateTime PingedAt { get; init; }

    /// <summary>
    /// Error message if ping failed.
    /// </summary>
    public string? ErrorMessage { get; init; }
}

/// <summary>
/// Enumeration of possible connection statuses.
/// </summary>
public enum ConnectionStatus
{
    /// <summary>
    /// Connection status is unknown.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// Machine is connected and responsive.
    /// </summary>
    Connected = 1,

    /// <summary>
    /// Machine is disconnected.
    /// </summary>
    Disconnected = 2,

    /// <summary>
    /// Connection is in progress.
    /// </summary>
    Connecting = 3,

    /// <summary>
    /// Connection failed.
    /// </summary>
    Failed = 4,

    /// <summary>
    /// Connection timed out.
    /// </summary>
    Timeout = 5
}
