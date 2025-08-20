using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Common;
using NexusCore.Core.MTI;
using NexusCore.Infrastructure.Messaging.RabbitMQ;

namespace NexusCore.Infrastructure.MTI;

/// <summary>
/// Implementation of MTI (Machine Tool Interface) service for chocolate tempering machines.
/// This is a simplified implementation that can be extended with actual hardware communication protocols.
/// </summary>
public sealed class MTIService : Application.Common.Interfaces.IMTIService, IDisposable
{
    private readonly ILogger<MTIService> _logger;
    private readonly RabbitMQMachineService _rabbitMQService;
    private readonly ConcurrentDictionary<string, MTIConnection> _connections = new();
    private readonly ConcurrentDictionary<string, MTIConnectionParameters> _connectionParams = new();
    private readonly Timer _healthCheckTimer;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="MTIService"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="rabbitMQService">The RabbitMQ service.</param>
    public MTIService(ILogger<MTIService> logger, RabbitMQMachineService rabbitMQService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _rabbitMQService = rabbitMQService ?? throw new ArgumentNullException(nameof(rabbitMQService));

        // Start health check timer (every 30 seconds)
        _healthCheckTimer = new Timer(PerformHealthCheck, null, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
    }

    /// <inheritdoc />
    public async Task<Result> ConnectAsync(string machineId, MTIConnectionParameters connectionParams, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(machineId))
            {
                return Result.Failure(Error.Validation("Machine ID cannot be empty."));
            }

            if (connectionParams == null)
            {
                return Result.Failure(Error.Validation("Connection parameters cannot be null."));
            }

            // Check if already connected
            if (_connections.ContainsKey(machineId))
            {
                var existingStatus = GetConnectionStatus(machineId);
                if (existingStatus == MTIConnectionStatus.Connected)
                {
                    return Result.Success();
                }
            }

            // Store connection parameters
            _connectionParams.AddOrUpdate(machineId, connectionParams, (_, _) => connectionParams);

            // Create connection
            var connection = new MTIConnection(machineId, connectionParams);
            
            // Update status to connecting
            connection.Status = MTIConnectionStatus.Connecting;
            _connections.AddOrUpdate(machineId, connection, (_, _) => connection);
            


            // Simulate connection process
            await Task.Delay(1000, cancellationToken);

            // Validate connection parameters
            var validationResult = ValidateConnectionParameters(connectionParams);
            if (validationResult.IsFailure)
            {
                connection.Status = MTIConnectionStatus.Error;
                connection.LastError = validationResult.Error.Message;

                return validationResult;
            }

            // Send connection command via RabbitMQ
            await _rabbitMQService.SendMachineConnectionCommandAsync(machineId, connectionParams);

            // Mark as connected
            connection.Status = MTIConnectionStatus.Connected;
            connection.ConnectedAt = DateTime.UtcNow;
            connection.LastError = null;



            _logger.LogInformation("Successfully connected to machine {MachineId} via {ConnectionType} and sent RabbitMQ command",
                machineId, connectionParams.ConnectionType);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error connecting to machine {MachineId}", machineId);
            
            if (_connections.TryGetValue(machineId, out var connection))
            {
                connection.Status = MTIConnectionStatus.Error;
                connection.LastError = ex.Message;

            }

            return Result.Failure(Error.InternalServerError($"Failed to connect to machine {machineId}: {ex.Message}"));
        }
    }

    /// <inheritdoc />
    public async Task<Result> DisconnectAsync(string machineId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!_connections.TryGetValue(machineId, out var connection))
            {
                return Result.Success(); // Already disconnected
            }

            var oldStatus = connection.Status;

            // Send disconnection command via RabbitMQ
            await _rabbitMQService.SendMachineDisconnectionCommandAsync(machineId);

            connection.Status = MTIConnectionStatus.Disconnected;
            connection.DisconnectedAt = DateTime.UtcNow;

            // Simulate disconnection process
            await Task.Delay(500, cancellationToken);



            _logger.LogInformation("Successfully disconnected from machine {MachineId} and sent RabbitMQ command", machineId);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disconnecting from machine {MachineId}", machineId);
            return Result.Failure(Error.InternalServerError($"Failed to disconnect from machine {machineId}: {ex.Message}"));
        }
    }









    /// <inheritdoc />
    public MTIConnectionStatus GetConnectionStatus(string machineId)
    {
        return _connections.TryGetValue(machineId, out var connection)
            ? connection.Status
            : MTIConnectionStatus.Disconnected;
    }

    /// <inheritdoc />
    public IEnumerable<string> GetConnectedMachines()
    {
        return _connections
            .Where(kvp => kvp.Value.Status == MTIConnectionStatus.Connected)
            .Select(kvp => kvp.Key)
            .ToList();
    }

    /// <summary>
    /// Validates connection parameters.
    /// </summary>
    /// <param name="parameters">The parameters to validate.</param>
    /// <returns>A result indicating success or failure.</returns>
    private static Result ValidateConnectionParameters(MTIConnectionParameters parameters)
    {
        switch (parameters.ConnectionType)
        {
            case MTIConnectionType.TcpIp:
                if (string.IsNullOrWhiteSpace(parameters.Host))
                    return Result.Failure(Error.Validation("Host is required for TCP/IP connections."));
                if (parameters.Port <= 0 || parameters.Port > 65535)
                    return Result.Failure(Error.Validation("Port must be between 1 and 65535."));
                break;

            case MTIConnectionType.Serial:
                if (string.IsNullOrWhiteSpace(parameters.SerialPort))
                    return Result.Failure(Error.Validation("Serial port is required for serial connections."));
                if (parameters.BaudRate <= 0)
                    return Result.Failure(Error.Validation("Baud rate must be greater than 0."));
                break;

            case MTIConnectionType.Usb:
                // USB validation logic would go here
                break;
        }

        return Result.Success();
    }

    /// <summary>
    /// Validates that a value matches the expected data type.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="dataType">The expected data type.</param>
    /// <returns>A result indicating success or failure.</returns>
    private static Result ValidateValueType(object value, MTIDataType dataType)
    {
        return dataType switch
        {
            MTIDataType.Bool when value is bool => Result.Success(),
            MTIDataType.Int16 when value is short => Result.Success(),
            MTIDataType.Int16 when value is int => Result.Success(),
            MTIDataType.UInt16 when value is ushort => Result.Success(),
            MTIDataType.UInt16 when value is uint => Result.Success(),
            MTIDataType.Int32 when value is int => Result.Success(),
            MTIDataType.UInt32 when value is uint => Result.Success(),
            MTIDataType.Float when value is float => Result.Success(),
            MTIDataType.Float when value is double => Result.Success(),
            MTIDataType.Double when value is double => Result.Success(),
            MTIDataType.String when value is string => Result.Success(),
            _ => Result.Failure(Error.Validation($"Value type {value.GetType().Name} does not match expected type {dataType}."))
        };
    }

    /// <summary>
    /// Generates simulated values for testing purposes.
    /// </summary>
    /// <param name="address">The register address.</param>
    /// <param name="dataType">The data type.</param>
    /// <returns>A simulated value.</returns>
    private static object GenerateSimulatedValue(int address, MTIDataType dataType)
    {
        var random = new Random(address); // Use address as seed for consistent values

        return dataType switch
        {
            MTIDataType.Bool => random.Next(0, 2) == 1,
            MTIDataType.Int16 => (short)random.Next(-32768, 32767),
            MTIDataType.UInt16 => (ushort)random.Next(0, 65535),
            MTIDataType.Int32 => random.Next(),
            MTIDataType.UInt32 => (uint)random.Next(),
            MTIDataType.Float => (float)(random.NextDouble() * 100),
            MTIDataType.Double => random.NextDouble() * 100,
            MTIDataType.String => $"Value_{address}_{random.Next(1000, 9999)}",
            _ => 0
        };
    }

    /// <summary>
    /// Applies scaling and offset to a raw value.
    /// </summary>
    /// <param name="rawValue">The raw value.</param>
    /// <param name="scalingFactor">The scaling factor.</param>
    /// <param name="offset">The offset.</param>
    /// <returns>The scaled value.</returns>
    private static object ApplyScaling(object rawValue, decimal? scalingFactor, decimal? offset)
    {
        if (rawValue is not IConvertible convertible)
            return rawValue;

        try
        {
            var numericValue = Convert.ToDecimal(convertible);

            if (scalingFactor.HasValue)
                numericValue *= scalingFactor.Value;

            if (offset.HasValue)
                numericValue += offset.Value;

            return numericValue;
        }
        catch
        {
            return rawValue;
        }
    }

    /// <summary>
    /// Applies reverse scaling and offset to a value before writing.
    /// </summary>
    /// <param name="value">The value to reverse scale.</param>
    /// <param name="scalingFactor">The scaling factor.</param>
    /// <param name="offset">The offset.</param>
    /// <returns>The reverse scaled value.</returns>
    private static object ApplyReverseScaling(object value, decimal? scalingFactor, decimal? offset)
    {
        if (value is not IConvertible convertible)
            return value;

        try
        {
            var numericValue = Convert.ToDecimal(convertible);

            if (offset.HasValue)
                numericValue -= offset.Value;

            if (scalingFactor.HasValue && scalingFactor.Value != 0)
                numericValue /= scalingFactor.Value;

            return numericValue;
        }
        catch
        {
            return value;
        }
    }

    /// <summary>
    /// Performs health check on all connections.
    /// </summary>
    /// <param name="state">The timer state.</param>
    private void PerformHealthCheck(object? state)
    {
        try
        {
            var now = DateTime.UtcNow;
            var timeout = TimeSpan.FromMinutes(5); // 5 minute timeout

            foreach (var kvp in _connections.ToList())
            {
                var connection = kvp.Value;
                
                if (connection.Status == MTIConnectionStatus.Connected &&
                    now - connection.LastActivity > timeout)
                {
                    _logger.LogWarning("Machine {MachineId} connection timed out", kvp.Key);
                    
                    var oldStatus = connection.Status;
                    connection.Status = MTIConnectionStatus.Error;
                    connection.LastError = "Connection timeout";
                    

                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during health check");
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
            return;

        _healthCheckTimer?.Dispose();

        // Disconnect all machines
        foreach (var machineId in GetConnectedMachines().ToList())
        {
            try
            {
                DisconnectAsync(machineId).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disconnecting machine {MachineId} during disposal", machineId);
            }
        }

        _connections.Clear();
        _connectionParams.Clear();

        _disposed = true;
    }
}

/// <summary>
/// Represents an MTI connection to a machine.
/// </summary>
internal sealed class MTIConnection
{
    /// <summary>
    /// Gets the machine ID.
    /// </summary>
    public string MachineId { get; }

    /// <summary>
    /// Gets the connection parameters.
    /// </summary>
    public MTIConnectionParameters Parameters { get; }

    /// <summary>
    /// Gets or sets the connection status.
    /// </summary>
    public MTIConnectionStatus Status { get; set; } = MTIConnectionStatus.Disconnected;

    /// <summary>
    /// Gets or sets when the connection was established.
    /// </summary>
    public DateTime? ConnectedAt { get; set; }

    /// <summary>
    /// Gets or sets when the connection was closed.
    /// </summary>
    public DateTime? DisconnectedAt { get; set; }

    /// <summary>
    /// Gets or sets the last activity time.
    /// </summary>
    public DateTime LastActivity { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the last error message.
    /// </summary>
    public string? LastError { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MTIConnection"/> class.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="parameters">The connection parameters.</param>
    public MTIConnection(string machineId, MTIConnectionParameters parameters)
    {
        MachineId = machineId;
        Parameters = parameters;
    }
}
