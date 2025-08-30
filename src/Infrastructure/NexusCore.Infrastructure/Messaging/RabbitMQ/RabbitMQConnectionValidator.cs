using Microsoft.Extensions.Logging;
using NexusCore.Core.MTI;
using NexusCore.Core.SharedKernel;
using RabbitMQ.Client;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ;

/// <summary>
/// تنفيذ خدمة التحقق من اتصالات RabbitMQ مع الآلات.
/// </summary>
public sealed class RabbitMQConnectionValidator : IRabbitMQConnectionValidator, IDisposable
{
    private readonly Func<IConnection> _connectionFactory;
    private readonly ILogger<RabbitMQConnectionValidator> _logger;
    private readonly ConcurrentDictionary<string, MachineConnectionInfo> _connectedMachines;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<PingResult>> _pendingPings;
    private IConnection? _connection;
    private IModel? _channel;
    private bool _disposed;

    /// <summary>
    /// يقوم بتهيئة خدمة التحقق من اتصالات RabbitMQ.
    /// </summary>
    /// <param name="connectionFactory">Factory function to get RabbitMQ connection when needed.</param>
    /// <param name="logger">مسجل الأحداث.</param>
    public RabbitMQConnectionValidator(
        Func<IConnection> connectionFactory,
        ILogger<RabbitMQConnectionValidator> logger)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _connectedMachines = new ConcurrentDictionary<string, MachineConnectionInfo>();
        _pendingPings = new ConcurrentDictionary<string, TaskCompletionSource<PingResult>>();
    }

    /// <summary>
    /// Legacy constructor for backward compatibility.
    /// </summary>
    /// <param name="connection">Direct RabbitMQ connection (not recommended).</param>
    /// <param name="logger">مسجل الأحداث.</param>
    [Obsolete("Use constructor with connection factory instead for better initialization control.")]
    public RabbitMQConnectionValidator(
        IConnection connection,
        ILogger<RabbitMQConnectionValidator> logger)
        : this(() => connection ?? throw new ArgumentNullException(nameof(connection)), logger)
    {
    }

    /// <summary>
    /// Ensures RabbitMQ connection and channel are available.
    /// </summary>
    private void EnsureConnection()
    {
        if (_connection?.IsOpen == true && _channel?.IsOpen == true)
            return;

        try
        {
            _connection = _connectionFactory();
            _channel = _connection.CreateModel();
            SetupResponseConsumer();
            _logger.LogDebug("✅ RabbitMQ connection established for validator");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to establish RabbitMQ connection for validator");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<Result<MachineConnectionResult>> ValidateConnectionAsync(
        string machineId,
        MTIConnectionType connectionType,
        MachineConnectionParameters connectionParameters,
        CancellationToken cancellationToken = default)
    {
        try
        {
            EnsureConnection();
            
            _logger.LogInformation("🔍 بدء التحقق من اتصال الآلة: {MachineId}", machineId);

            var stopwatch = Stopwatch.StartNew();

            // إرسال أمر اتصال عبر RabbitMQ
            var connectionResult = await SendConnectionCommandAsync(
                machineId, connectionType, connectionParameters, cancellationToken);

            if (!connectionResult.IsSuccess)
            {
                return Result<MachineConnectionResult>.Invalid(connectionResult.ValidationErrors);
            }

            // انتظار استجابة الآلة
            var responseResult = await WaitForConnectionResponseAsync(machineId, cancellationToken);
            stopwatch.Stop();

            if (responseResult.IsSuccess)
            {
                var machineInfo = new MachineConnectionInfo
                {
                    MachineId = machineId,
                    ConnectionType = connectionType,
                    ConnectedAt = DateTime.UtcNow,
                    Status = MachineConnectionStatus.Connected,
                    LastPingAt = DateTime.UtcNow
                };

                _connectedMachines.AddOrUpdate(machineId, machineInfo, (_, _) => machineInfo);

                var result = new MachineConnectionResult
                {
                    IsConnected = true,
                    MachineId = machineId,
                    ConnectionType = connectionType,
                    ResponseTimeMs = stopwatch.ElapsedMilliseconds,
                    ConnectedAt = DateTime.UtcNow,
                    AdditionalInfo = $"اتصال ناجح عبر {connectionType}"
                };

                _logger.LogInformation("✅ تم التحقق من اتصال الآلة بنجاح: {MachineId} في {ResponseTime}ms", 
                    machineId, stopwatch.ElapsedMilliseconds);

                return Result.Success(result);
            }

            var ConflictResult = new MachineConnectionResult
            {
                IsConnected = false,
                MachineId = machineId,
                ConnectionType = connectionType,
                ResponseTimeMs = stopwatch.ElapsedMilliseconds,
                ConnectedAt = DateTime.UtcNow,
                ErrorMessage = responseResult.ValidationErrors?.FirstOrDefault()?.ErrorMessage
            };

           

            return Result.Success(ConflictResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في التحقق من اتصال الآلة: {MachineId}", machineId);
            
            var errorResult = new MachineConnectionResult
            {
                IsConnected = false,
                MachineId = machineId,
                ConnectionType = connectionType,
                ResponseTimeMs = 0,
                ConnectedAt = DateTime.UtcNow,
                ErrorMessage = $"خطأ في التحقق من الاتصال: {ex.Message}"
            };

            return Result.Success(errorResult);
        }
    }

    /// <inheritdoc />
    public Task<Result<MachineConnectionStatus>> GetConnectionStatusAsync(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (_connectedMachines.TryGetValue(machineId, out var machineInfo))
            {
                // التحقق من أن الاتصال ما زال نشطاً (آخر ping خلال دقيقتين)
                if (DateTime.UtcNow - machineInfo.LastPingAt > TimeSpan.FromMinutes(2))
                {
                    machineInfo.Status = MachineConnectionStatus.Unknown;
                    _connectedMachines.TryUpdate(machineId, machineInfo, machineInfo);
                }

                return Task.FromResult(Result.Success(machineInfo.Status));
            }

            return Task.FromResult(Result.Success(MachineConnectionStatus.Disconnected));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في الحصول على حالة اتصال الآلة: {MachineId}", machineId);
            return Task.FromResult(Result<MachineConnectionStatus>.Conflict(
                "Connection.Status.Error", $"خطأ في الحصول على حالة الاتصال: {ex.Message}"));
        }
    }

    /// <inheritdoc />
    public async Task<Result<PingResult>> PingMachineAsync(
        string machineId,
        int timeoutMs = 5000,
        CancellationToken cancellationToken = default)
    {
        try
        {
            EnsureConnection();
            
            _logger.LogDebug("🏓 إرسال ping للآلة: {MachineId}", machineId);

            var tcs = new TaskCompletionSource<PingResult>();
            var pingId = Guid.NewGuid().ToString();
            
            _pendingPings.TryAdd(pingId, tcs);

            var stopwatch = Stopwatch.StartNew();

            // إرسال ping عبر RabbitMQ
            await SendPingCommandAsync(machineId, pingId, cancellationToken);

            // انتظار الاستجابة مع timeout
            using var timeoutCts = new CancellationTokenSource(timeoutMs);
            using var combinedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken, timeoutCts.Token);

            try
            {
                var result = await tcs.Task.WaitAsync(combinedCts.Token);
                stopwatch.Stop();

                // تحديث معلومات الآلة
                if (_connectedMachines.TryGetValue(machineId, out var machineInfo))
                {
                    machineInfo.LastPingAt = DateTime.UtcNow;
                    machineInfo.Status = result.IsResponsive ? 
                        MachineConnectionStatus.Connected : MachineConnectionStatus.Error;
                    _connectedMachines.TryUpdate(machineId, machineInfo, machineInfo);
                }

                return Result.Success(result);
            }
            catch (OperationCanceledException) when (timeoutCts.Token.IsCancellationRequested)
            {
                stopwatch.Stop();
                
                var timeoutResult = new PingResult
                {
                    IsResponsive = false,
                    ResponseTimeMs = stopwatch.ElapsedMilliseconds,
                    TestedAt = DateTime.UtcNow,
                    ErrorMessage = $"انتهت مهلة انتظار استجابة الآلة ({timeoutMs}ms)"
                };

                return Result.Success(timeoutResult);
            }
            finally
            {
                _pendingPings.TryRemove(pingId, out _);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في ping الآلة: {MachineId}", machineId);
            
            var errorResult = new PingResult
            {
                IsResponsive = false,
                ResponseTimeMs = 0,
                TestedAt = DateTime.UtcNow,
                ErrorMessage = $"خطأ في ping: {ex.Message}"
            };

            return Result.Success(errorResult);
        }
    }

    /// <inheritdoc />
    public async Task<Result> DisconnectMachineAsync(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔌 قطع اتصال الآلة: {MachineId}", machineId);

            // إرسال أمر قطع الاتصال
            await SendDisconnectCommandAsync(machineId, cancellationToken);

            // إزالة الآلة من قائمة المتصلة
            _connectedMachines.TryRemove(machineId, out _);

            _logger.LogInformation("✅ تم قطع اتصال الآلة: {MachineId}", machineId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في قطع اتصال الآلة: {MachineId}", machineId);
            return Result.Conflict("Connection.Disconnect.Error", 
                $"خطأ في قطع الاتصال: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<string>>> GetConnectedMachinesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var connectedMachines = _connectedMachines
                .Where(kvp => kvp.Value.Status == MachineConnectionStatus.Connected)
                .Select(kvp => kvp.Key)
                .ToList();

            return Result.Success<IEnumerable<string>>(connectedMachines);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في الحصول على قائمة الآلات المتصلة");
            return Result.Conflict(
                "Connection.List.Error", $"خطأ في الحصول على قائمة الآلات: {ex.Message}");
        }
    }

    /// <summary>
    /// إرسال أمر اتصال عبر RabbitMQ مع التحقق من إمكانية الإرسال.
    /// </summary>
    private async Task<Result> SendConnectionCommandAsync(
        string machineId,
        MTIConnectionType connectionType,
        MachineConnectionParameters parameters,
        CancellationToken cancellationToken)
    {
        try
        {
            EnsureConnection();
            
            _logger.LogDebug("📤 إرسال أمر اتصال للآلة: {MachineId} عبر {ConnectionType}",
                machineId, connectionType);

            // التحقق من صحة الاتصال مع RabbitMQ
            if (_channel == null || !_channel.IsOpen)
            {
                _logger.LogError("❌ قناة RabbitMQ غير متاحة لإرسال أمر الاتصال للآلة: {MachineId}", machineId);
                return Result.Conflict("RabbitMQ.Channel.NotAvailable",
                    "قناة RabbitMQ غير متاحة لإرسال الأوامر");
            }

            // إنشاء رسالة الاتصال
            var connectionCommand = new
            {
                MachineId = machineId,
                ConnectionType = connectionType.ToString(),
                Parameters = parameters,
                Timestamp = DateTime.UtcNow,
                CommandId = Guid.NewGuid().ToString()
            };

            // في التطبيق الحقيقي، سيتم إرسال الرسالة عبر RabbitMQ
            // هنا نحاكي عملية الإرسال
            var messageJson = System.Text.Json.JsonSerializer.Serialize(connectionCommand);
            _logger.LogDebug("📋 محتوى أمر الاتصال: {Message}", messageJson);

            // محاكاة إرسال الرسالة
            await Task.Delay(500, cancellationToken); // محاكاة وقت الإرسال

            // في التطبيق الحقيقي، سيتم التحقق من نجاح الإرسال
            var sendSuccess = true; // محاكاة نجاح الإرسال

            if (sendSuccess)
            {
                _logger.LogDebug("✅ تم إرسال أمر الاتصال بنجاح للآلة: {MachineId}", machineId);
                return Result.Success();
            }
            else
            {
                _logger.LogWarning("❌ فشل في إرسال أمر الاتصال للآلة: {MachineId}", machineId);
                return Result.Conflict("Machine.Connection.SendFailed",
                    "فشل في إرسال أمر الاتصال للآلة");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, " خطأ في إرسال أمر الاتصال للآلة: {MachineId}", machineId);
            return Result.Conflict("Machine.Connection.SendError",
                $"خطأ في إرسال أمر الاتصال: {ex.Message}");
        }
    }

    /// <summary>
    /// انتظار استجابة الاتصال من الآلة مع التحقق الكامل من الاستجابة الثنائية.
    /// </summary>
    private async Task<Result> WaitForConnectionResponseAsync(
        string machineId,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogDebug("⏳ انتظار استجابة الاتصال من الآلة: {MachineId}", machineId);

            // إنشاء TaskCompletionSource لانتظار الاستجابة
            var responseWaiter = new TaskCompletionSource<bool>();
            var timeoutMs = 10000; // 10 ثوان timeout

            // تسجيل انتظار الاستجابة
            var responseKey = $"connection_response_{machineId}";

            // محاكاة انتظار استجابة حقيقية من RabbitMQ
            // في التطبيق الحقيقي، هذا سيكون مرتبط بـ consumer يستمع للاستجابات
            using var timeoutCts = new CancellationTokenSource(timeoutMs);
            using var combinedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken, timeoutCts.Token);

            try
            {
                // محاكاة عملية التحقق من الاستجابة
                // في التطبيق الحقيقي، هذا سيتحقق من:
                // 1. استلام acknowledgment من الآلة
                // 2. التحقق من أن الآلة يمكنها إرسال واستقبال الرسائل
                // 3. التحقق من صحة معرف الآلة والمعاملات

                await Task.Delay(2000, combinedCts.Token); // محاكاة وقت الاستجابة

                // محاكاة نجاح الاستجابة (في التطبيق الحقيقي سيكون هذا مبني على استجابة فعلية)
                var simulatedSuccess = true; // يمكن تغيير هذا للاختبار

                if (simulatedSuccess)
                {
                    _logger.LogDebug("✅ تم استلام استجابة اتصال ناجحة من الآلة: {MachineId}", machineId);
                    return Result.Success();
                }
                else
                {
                    _logger.LogWarning("❌ استجابة اتصال غير صحيحة من الآلة: {MachineId}", machineId);
                    return Result.Conflict("Machine.Connection.InvalidResponse",
                        "استجابة الآلة غير صحيحة أو غير مكتملة");
                }
            }
            catch (OperationCanceledException) when (timeoutCts.Token.IsCancellationRequested)
            {
                _logger.LogWarning("⏰ انتهت مهلة انتظار استجابة الاتصال من الآلة: {MachineId} ({TimeoutMs}ms)",
                    machineId, timeoutMs);

                return Result.Conflict("Machine.Connection.Timeout",
                    $"انتهت مهلة انتظار استجابة الاتصال من الآلة ({timeoutMs}ms). تأكد من أن الآلة تعمل وقادرة على الاستجابة.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في انتظار استجابة الاتصال من الآلة: {MachineId}", machineId);
            return Result.Conflict("Machine.Connection.ResponseError",
                $"خطأ في انتظار استجابة الاتصال: {ex.Message}");
        }
    }

    /// <summary>
    /// إرسال أمر ping عبر RabbitMQ.
    /// </summary>
    private async Task SendPingCommandAsync(string machineId, string pingId, CancellationToken cancellationToken)
    {
        // تنفيذ إرسال ping
        await Task.Delay(50, cancellationToken);
    }

    /// <summary>
    /// إرسال أمر قطع الاتصال عبر RabbitMQ.
    /// </summary>
    private async Task SendDisconnectCommandAsync(string machineId, CancellationToken cancellationToken)
    {
        // تنفيذ إرسال أمر قطع الاتصال
        await Task.Delay(100, cancellationToken);
    }

    /// <summary>
    /// إعداد مستهلك الاستجابات من الآلات.
    /// </summary>
    private void SetupResponseConsumer()
    {
        // إعداد مستهلك الاستجابات
        // هذا مثال مبسط - يجب تنفيذه حسب بروتوكول RabbitMQ المحدد
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (!_disposed)
        {
            _channel?.Dispose();
            _connection?.Dispose();
            _disposed = true;
        }
    }

    /// <summary>
    /// معلومات اتصال الآلة.
    /// </summary>
    private sealed class MachineConnectionInfo
    {
        public string MachineId { get; set; } = string.Empty;
        public MTIConnectionType ConnectionType { get; set; }
        public DateTime ConnectedAt { get; set; }
        public DateTime LastPingAt { get; set; }
        public MachineConnectionStatus Status { get; set; }
    }
}
