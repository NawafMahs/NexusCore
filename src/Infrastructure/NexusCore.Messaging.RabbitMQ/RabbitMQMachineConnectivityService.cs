using Microsoft.Extensions.Logging;
using NexusCore.Domain.Common.Interfaces;
using NexusCore.Core.Common;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Messaging.RabbitMQ;

/// <summary>
/// RabbitMQ implementation of machine connectivity service.
/// Provides machine connectivity validation through RabbitMQ communication.
/// </summary>
public sealed class RabbitMQMachineConnectivityService : IMachineConnectivityService
{
    private readonly IRabbitMQConnectionValidator _connectionValidator;
    private readonly ILogger<RabbitMQMachineConnectivityService> _logger;

    /// <summary>
    /// Initializes a new instance of the RabbitMQ machine connectivity service.
    /// </summary>
    /// <param name="connectionValidator">The RabbitMQ connection validator.</param>
    /// <param name="logger">The logger.</param>
    public RabbitMQMachineConnectivityService(
        IRabbitMQConnectionValidator connectionValidator,
        ILogger<RabbitMQMachineConnectivityService> logger)
    {
        _connectionValidator = connectionValidator ?? throw new ArgumentNullException(nameof(connectionValidator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<bool>> IsMachineConnectedAsync(string machineId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("التحقق من اتصال الآلة: {MachineId}", machineId);

            var statusResult = await _connectionValidator.GetConnectionStatusAsync(machineId, cancellationToken);
            if (!statusResult.IsSuccess)
            {
                _logger.LogWarning("⚠ فشل في الحصول على حالة اتصال الآلة: {MachineId}",
                    machineId);
                return Result.Success(false);
            }

            var isConnected = statusResult.Value == MachineConnectionStatus.Connected;

            // إذا كانت متصلة، تحقق من الاستجابة
            if (isConnected)
            {
                var pingResult = await _connectionValidator.PingMachineAsync(machineId, 3000, cancellationToken);
                if (!pingResult.IsSuccess || !pingResult.Value.IsResponsive)
                {
                    _logger.LogDebug("📡 الآلة {MachineId} متصلة لكن لا تستجيب للـ ping", machineId);
                    return Result.Success(false);
                }
            }

            _logger.LogDebug(" حالة اتصال الآلة {MachineId}: {IsConnected}", machineId, isConnected);
            return Result.Success(isConnected);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, " خطأ في التحقق من اتصال الآلة: {MachineId}", machineId);
            return Result.Conflict("Machine.Connectivity.CheckFailed",
                $"فشل في التحقق من اتصال الآلة: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<MachineConnectivityStatus>> GetConnectivityStatusAsync(string machineId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug(" الحصول على حالة اتصال الآلة: {MachineId}", machineId);

            var statusResult = await _connectionValidator.GetConnectionStatusAsync(machineId, cancellationToken);
            if (!statusResult.IsSuccess)
            {
                return Result.Conflict("Nawaf");
            }

            var rabbitMQStatus = statusResult.Value;
            var connectionStatus = MapToConnectionStatus(rabbitMQStatus);
            var isConnected = connectionStatus == ConnectionStatus.Connected;

            // محاولة ping للحصول على وقت الاستجابة
            long? pingResponseTime = null;
            if (isConnected)
            {
                var pingResult = await _connectionValidator.PingMachineAsync(machineId, 3000, cancellationToken);
                if (pingResult.IsSuccess && pingResult.Value.IsResponsive)
                {
                    pingResponseTime = pingResult.Value.ResponseTimeMs;
                }
                else
                {
                    // إذا لم تستجب للـ ping، غير الحالة
                    isConnected = false;
                    connectionStatus = ConnectionStatus.Failed;
                }
            }

            var connectivityStatus = new MachineConnectivityStatus
            {
                MachineId = machineId,
                IsConnected = isConnected,
                Status = connectionStatus,
                LastConnectedAt = isConnected ? DateTime.UtcNow : null,
                LastPingResponseTimeMs = pingResponseTime,
                StatusDetails = GetStatusDetails(connectionStatus, pingResponseTime)
            };

            _logger.LogDebug(" حالة اتصال الآلة {MachineId}: {Status} (متصلة: {IsConnected})",
                machineId, connectionStatus, isConnected);

            return Result.Success(connectivityStatus);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, " خطأ في الحصول على حالة اتصال الآلة: {MachineId}", machineId);
            return Result.Conflict("Machine.Connectivity.StatusFailed",
                $"فشل في الحصول على حالة اتصال الآلة: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<MachinePingResult>> PingMachineAsync(string machineId, int timeoutMs = 3000, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug(" ping الآلة: {MachineId} (timeout: {TimeoutMs}ms)", machineId, timeoutMs);

            var pingResult = await _connectionValidator.PingMachineAsync(machineId, timeoutMs, cancellationToken);
            if (!pingResult.IsSuccess)
            {
                return Result.Conflict("");
            }

            var result = new MachinePingResult
            {
                IsResponsive = pingResult.Value.IsResponsive,
                ResponseTimeMs = pingResult.Value.ResponseTimeMs,
                PingedAt = pingResult.Value.TestedAt,
                ErrorMessage = pingResult.Value.ErrorMessage
            };

            _logger.LogDebug(" نتيجة ping الآلة {MachineId}: {IsResponsive} ({ResponseTime}ms)",
                machineId, result.IsResponsive, result.ResponseTimeMs);

            return Result.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, " خطأ في ping الآلة: {MachineId}", machineId);
            return Result.Conflict("Machine.Ping.Failed",
                $"فشل في ping الآلة: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<string>>> GetConnectedMachinesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug(" الحصول على قائمة الآلات المتصلة");

            var connectedMachinesResult = await _connectionValidator.GetConnectedMachinesAsync(cancellationToken);
            if (!connectedMachinesResult.IsSuccess)
            {
                return Result.Conflict("");
            }

            var connectedMachines = connectedMachinesResult.Value.ToList();
            _logger.LogDebug("تم العثور على {Count} آلة متصلة", connectedMachines.Count);

            return Result.Success<IEnumerable<string>>(connectedMachines);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, " خطأ في الحصول على قائمة الآلات المتصلة");
            return Result.Conflict("Machine.ConnectedList.Failed",
                $"فشل في الحصول على قائمة الآلات المتصلة: {ex.Message}");
        }
    }

    /// <summary>
    /// Maps RabbitMQ connection status to generic connection status.
    /// </summary>
    private static ConnectionStatus MapToConnectionStatus(MachineConnectionStatus rabbitMQStatus)
    {
        return rabbitMQStatus switch
        {
            MachineConnectionStatus.Connected => ConnectionStatus.Connected,
            MachineConnectionStatus.Disconnected => ConnectionStatus.Disconnected,
            MachineConnectionStatus.Connecting => ConnectionStatus.Connecting,
            MachineConnectionStatus.Disconnecting => ConnectionStatus.Disconnected,
            MachineConnectionStatus.Error => ConnectionStatus.Failed,
            MachineConnectionStatus.Unknown => ConnectionStatus.Unknown,
            _ => ConnectionStatus.Unknown
        };
    }

    /// <summary>
    /// Gets the current connectivity status of a machine.
    /// </summary>
    public async Task<Result<MachineConnectivityStatus>> GetMachineConnectivityStatusAsync(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Getting connectivity status for machine {MachineId}", machineId);

            // Check if machine is connected
            var isConnectedResult = await IsMachineConnectedAsync(machineId, cancellationToken);
            if (!isConnectedResult.IsSuccess)
            {
                return Result<MachineConnectivityStatus>.Error(isConnectedResult.Errors.FirstOrDefault() ?? "Unknown error");
            }

            // Ping the machine to get response time
            var pingResult = await PingMachineAsync(machineId, 3000, cancellationToken);

            var status = new MachineConnectivityStatus
            {
                MachineId = machineId,
                IsConnected = isConnectedResult.Value,
                Status = isConnectedResult.Value ? ConnectionStatus.Connected : ConnectionStatus.Disconnected,
                LastConnectedAt = isConnectedResult.Value ? DateTime.UtcNow : null,
                LastPingResponseTimeMs = pingResult.IsSuccess ? pingResult.Value.ResponseTimeMs : null,
                StatusDetails = GetStatusDetails(
                    isConnectedResult.Value ? ConnectionStatus.Connected : ConnectionStatus.Disconnected,
                    pingResult.IsSuccess ? pingResult.Value.ResponseTimeMs : null)
            };

            return Result<MachineConnectivityStatus>.Success(status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting connectivity status for machine {MachineId}", machineId);
            return Result<MachineConnectivityStatus>.Error($"Failed to get connectivity status: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets connectivity status for multiple machines.
    /// </summary>
    public async Task<Result<IEnumerable<MachineConnectivityStatus>>> GetMultipleMachineConnectivityStatusAsync(
        IEnumerable<string> machineIds,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Getting connectivity status for {MachineCount} machines", machineIds.Count());

            var tasks = machineIds.Select(async machineId =>
            {
                var result = await GetMachineConnectivityStatusAsync(machineId, cancellationToken);
                return result.IsSuccess ? result.Value : new MachineConnectivityStatus
                {
                    MachineId = machineId,
                    IsConnected = false,
                    Status = ConnectionStatus.Failed,
                    StatusDetails = result.Errors.FirstOrDefault() ?? "Unknown error"
                };
            });

            var statuses = await Task.WhenAll(tasks);
            return Result<IEnumerable<MachineConnectivityStatus>>.Success(statuses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting connectivity status for multiple machines");
            return Result<IEnumerable<MachineConnectivityStatus>>.Error($"Failed to get connectivity status: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets detailed status description.
    /// </summary>
    private static string GetStatusDetails(ConnectionStatus status, long? pingResponseTime)
    {
        return status switch
        {
            ConnectionStatus.Connected when pingResponseTime.HasValue =>
                $"متصلة ومستجيبة (وقت الاستجابة: {pingResponseTime}ms)",
            ConnectionStatus.Connected => "متصلة",
            ConnectionStatus.Disconnected => "غير متصلة",
            ConnectionStatus.Connecting => "في حالة اتصال",
            ConnectionStatus.Failed => "فشل في الاتصال",
            ConnectionStatus.Timeout => "انتهت مهلة الاتصال",
            ConnectionStatus.Unknown => "حالة غير معروفة",
            _ => "حالة غير محددة"
        };
    }
}
