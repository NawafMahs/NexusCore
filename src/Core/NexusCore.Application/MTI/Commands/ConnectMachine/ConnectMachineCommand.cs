using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.MTI;

namespace NexusCore.Application.MTI.Commands.ConnectMachine;

/// <summary>
/// Command to connect to a machine via MTI.
/// </summary>
public sealed record ConnectMachineCommand : ICommand
{
    /// <summary>
    /// Gets the machine ID.
    /// </summary>
    public string MachineId { get; init; } = default!;

    /// <summary>
    /// Gets the connection type.
    /// </summary>
    //public MTIConnectionType ConnectionType { get; init; }

    /// <summary>
    /// Gets the host address (for TCP/IP connections).
    /// </summary>
   // public string? Host { get; init; }

    /// <summary>
    /// Gets the port number (for TCP/IP connections).
    /// </summary>
  //  public int Port { get; init; } = 5672;

    /// <summary>
    /// Gets the serial port name (for serial connections).
    /// </summary>
   // public string? SerialPort { get; init; } = "COM4";

    /// <summary>
    /// Gets the baud rate (for serial connections).
    /// </summary>
    //public int BaudRate { get; init; } = 115200;

    /// <summary>
    /// Gets the parity setting (for serial connections).
    /// </summary>
    //public MTIParity Parity { get; init; } = MTIParity.None;

    /// <summary>
    /// Gets the stop bits setting (for serial connections).
    /// </summary>
    //public MTIStopBits StopBits { get; init; } = MTIStopBits.One;

    /// <summary>
    /// Gets the data bits setting (for serial connections).
    /// </summary>
    //public int DataBits { get; init; } = 8;

    /// <summary>
    /// Gets the connection timeout in milliseconds.
    /// </summary>
    public int TimeoutMs { get; init; } = 5000;

    /// <summary>
    /// Gets the retry count for failed operations.
    /// </summary>
   // public int RetryCount { get; init; } = 3;

    /// <summary>
    /// Gets the slave/unit ID (for Modbus connections).
    /// </summary>
   // public byte SlaveId { get; init; } = 1;
}
