using NexusCore.Core.Common;
using NexusCore.Core.MTI;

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
    Task<Result> ConnectAsync(string machineId, MTIConnectionParameters connectionParams, CancellationToken cancellationToken = default);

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

/// <summary>
/// MTI connection parameters.
/// </summary>
public sealed record MTIConnectionParameters
{
    /// <summary>
    /// Gets the connection type.
    /// </summary>
    public MTIConnectionType ConnectionType { get; init; }

    /// <summary>
    /// Gets the host address (for TCP/IP connections).
    /// </summary>
    public string? Host { get; init; }

    /// <summary>
    /// Gets the port number (for TCP/IP connections).
    /// </summary>
    public int Port { get; init; } = 502;

    /// <summary>
    /// Gets the serial port name (for serial connections).
    /// </summary>
    public string? SerialPort { get; init; }

    /// <summary>
    /// Gets the baud rate (for serial connections).
    /// </summary>
    public int BaudRate { get; init; } = 9600;

    /// <summary>
    /// Gets the parity setting (for serial connections).
    /// </summary>
    public MTIParity Parity { get; init; } = MTIParity.None;

    /// <summary>
    /// Gets the stop bits setting (for serial connections).
    /// </summary>
    public MTIStopBits StopBits { get; init; } = MTIStopBits.One;

    /// <summary>
    /// Gets the data bits setting (for serial connections).
    /// </summary>
    public int DataBits { get; init; } = 8;

    /// <summary>
    /// Gets the connection timeout in milliseconds.
    /// </summary>
    public int TimeoutMs { get; init; } = 5000;

    /// <summary>
    /// Gets the retry count for failed operations.
    /// </summary>
    public int RetryCount { get; init; } = 3;

    /// <summary>
    /// Gets the slave/unit ID (for Modbus connections).
    /// </summary>
    public byte SlaveId { get; init; } = 1;
}
