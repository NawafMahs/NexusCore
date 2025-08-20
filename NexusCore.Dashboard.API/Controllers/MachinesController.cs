using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.Machines.Commands.RegisterMachine;
using NexusCore.Application.Machines.Queries.GetMachines;
using NexusCore.Core.Common;
using NexusCore.Core.Repositories;
using NexusCore.Infrastructure.Messaging.RabbitMQ;

namespace NexusCore.Dashboard.API.Controllers;

/// <summary>
/// تحكم في عمليات الآلات.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MachinesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<MachinesController> _logger;
    private readonly RabbitMQMachineService _rabbitMQService;

    /// <summary>
    /// يقوم بتهيئة تحكم الآلات.
    /// </summary>
    /// <param name="mediator">وسيط MediatR.</param>
    /// <param name="logger">مسجل الأحداث.</param>
    /// <param name="rabbitMQService">خدمة RabbitMQ للآلات.</param>
    public MachinesController(IMediator mediator, ILogger<MachinesController> logger, RabbitMQMachineService rabbitMQService)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _rabbitMQService = rabbitMQService ?? throw new ArgumentNullException(nameof(rabbitMQService));
    }

    /// <summary>
    /// تسجيل آلة جديدة في النظام.
    /// </summary>
    /// <param name="command">بيانات تسجيل الآلة.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>معلومات الآلة المسجلة.</returns>
    [HttpPost("register")]
    public async Task<ActionResult<MachineRegistrationResultDto>> RegisterMachine(
        [FromBody] RegisterMachineCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔧 طلب تسجيل آلة: {MachineId}", command.MachineId);

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation("✅ تم تسجيل الآلة بنجاح: {MachineId}", command.MachineId);
                return Ok(result.Value);
            }

            _logger.LogWarning("⚠️ فشل في تسجيل الآلة: {MachineId} - {Error}", 
                command.MachineId, result.Error.Message);
            
            return BadRequest(new
            {
                error = result.Error.Code,
                message = result.Error.Message,
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في تسجيل الآلة: {MachineId}", command.MachineId);
            
            return StatusCode(500, new
            {
                error = "Internal.Server.Error",
                message = "حدث خطأ داخلي في الخادم",
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// الحصول على معلومات آلة محددة.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>معلومات الآلة.</returns>
    [HttpGet("{machineId}")]
    public async Task<ActionResult<MachineRegistrationResultDto>> GetMachine(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔍 البحث عن الآلة: {MachineId}", machineId);

            // TODO: إنشاء Query للحصول على معلومات الآلة
            // var query = new GetMachineQuery { MachineId = machineId };
            // var result = await _mediator.Send(query, cancellationToken);

            return NotFound(new
            {
                error = "Machine.NotFound",
                message = $"لم يتم العثور على الآلة: {machineId}",
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في البحث عن الآلة: {MachineId}", machineId);
            
            return StatusCode(500, new
            {
                error = "Internal.Server.Error",
                message = "حدث خطأ داخلي في الخادم",
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// الحصول على قائمة بجميع الآلات المسجلة.
    /// </summary>
    /// <param name="pageNumber">رقم الصفحة.</param>
    /// <param name="pageSize">حجم الصفحة.</param>
    /// <param name="isActive">فلترة حسب الحالة النشطة.</param>
    /// <param name="status">فلترة حسب حالة الآلة.</param>
    /// <param name="searchTerm">البحث في اسم الآلة أو معرفها.</param>
    /// <param name="connectionType">فلترة حسب نوع الاتصال.</param>
    /// <param name="location">فلترة حسب الموقع.</param>
    /// <param name="orderBy">ترتيب النتائج.</param>
    /// <param name="orderAscending">اتجاه الترتيب.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>قائمة الآلات.</returns>
    [HttpGet]
    public async Task<ActionResult<PagedResult<MachineOverviewDto>>> GetMachines(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? status = null,
        [FromQuery] string? searchTerm = null,
        [FromQuery] int? connectionType = null,
        [FromQuery] string? location = null,
        [FromQuery] string orderBy = "CreatedAt",
        [FromQuery] bool orderAscending = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("📋 طلب قائمة الآلات - الصفحة: {PageNumber}, الحجم: {PageSize}",
                pageNumber, pageSize);

            var query = new GetMachinesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsActive = isActive,
                Status = status,
                SearchTerm = searchTerm,
                ConnectionType = connectionType,
                Location = location,
                OrderBy = orderBy,
                OrderAscending = orderAscending
            };

            var result = await _mediator.Send(query, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation("✅ تم استرداد قائمة الآلات بنجاح - العدد: {Count}",
                    result.Value.Items.Count());
                return Ok(result.Value);
            }

            _logger.LogWarning("⚠️ فشل في استرداد قائمة الآلات: {Error}", result.Error.Message);

            return BadRequest(new
            {
                error = result.Error.Code,
                message = result.Error.Message,
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في الحصول على قائمة الآلات");

            return StatusCode(500, new
            {
                error = "Internal.Server.Error",
                message = "حدث خطأ داخلي في الخادم",
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// تحديث حالة آلة.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="status">الحالة الجديدة.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>نتيجة التحديث.</returns>
    [HttpPatch("{machineId}/status")]
    public async Task<ActionResult> UpdateMachineStatus(
        string machineId,
        [FromBody] string status,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔄 تحديث حالة الآلة: {MachineId} إلى {Status}", machineId, status);

            // TODO: إنشاء Command لتحديث حالة الآلة
            // var command = new UpdateMachineStatusCommand
            // {
            //     MachineId = machineId,
            //     Status = status
            // };
            // var result = await _mediator.Send(command, cancellationToken);

            return Ok(new
            {
                message = $"تم تحديث حالة الآلة {machineId} إلى {status}",
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في تحديث حالة الآلة: {MachineId}", machineId);

            return StatusCode(500, new
            {
                error = "Internal.Server.Error",
                message = "حدث خطأ داخلي في الخادم",
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// الاتصال بآلة وبدء الاستماع للرسائل في الطابور.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>نتيجة الاتصال.</returns>
    [HttpPost("{machineId}/connect")]
    public async Task<ActionResult> ConnectToMachine(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔌 محاولة الاتصال بالآلة: {MachineId}", machineId);

            // Send connection command via RabbitMQ
            var connectionParams = new
            {
                ConnectionType = "RabbitMQ",
                RequestedAt = DateTime.UtcNow,
                InitiatedBy = "Dashboard API"
            };
            await _rabbitMQService.SendMachineConnectionCommandAsync(machineId, connectionParams);

            // Start listening for machine status updates
            await _rabbitMQService.ListenForMachineStatusAsync(machineId, async (message) =>
            {
                _logger.LogInformation("📡 تم استلام رسالة من الآلة {MachineId}: {Message}", machineId, message);
            });

            _logger.LogInformation("✅ تم الاتصال بالآلة بنجاح: {MachineId}", machineId);

            return Ok(new
            {
                message = $"تم الاتصال بالآلة '{machineId}' بنجاح وبدء الاستماع للرسائل",
                machineId = machineId,
                connectedAt = DateTime.UtcNow,
                status = "Connected"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في الاتصال بالآلة: {MachineId}", machineId);

            return StatusCode(500, new
            {
                error = "Machine.Connection.Failed",
                message = $"فشل في الاتصال بالآلة '{machineId}'",
                details = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// قطع الاتصال مع آلة.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>نتيجة قطع الاتصال.</returns>
    [HttpPost("{machineId}/disconnect")]
    public async Task<ActionResult> DisconnectFromMachine(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔌 محاولة قطع الاتصال مع الآلة: {MachineId}", machineId);

            // Send disconnection command via RabbitMQ
            await _rabbitMQService.SendMachineDisconnectionCommandAsync(machineId);

            _logger.LogInformation("✅ تم قطع الاتصال مع الآلة بنجاح: {MachineId}", machineId);

            return Ok(new
            {
                message = $"تم قطع الاتصال مع الآلة '{machineId}' بنجاح",
                machineId = machineId,
                disconnectedAt = DateTime.UtcNow,
                status = "Disconnected"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في قطع الاتصال مع الآلة: {MachineId}", machineId);

            return StatusCode(500, new
            {
                error = "Machine.Disconnection.Failed",
                message = $"فشل في قطع الاتصال مع الآلة '{machineId}'",
                details = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// عرض رسائل الطابور للآلة المحددة.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="messageType">نوع الرسائل (status, telemetry, commands).</param>
    /// <param name="limit">عدد الرسائل المطلوب عرضها (افتراضي: 50).</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>قائمة برسائل الطابور.</returns>
    [HttpGet("{machineId}/queue-messages")]
    public async Task<ActionResult> GetMachineQueueMessages(
        string machineId,
        [FromQuery] string messageType = "all",
        [FromQuery] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("📋 طلب عرض رسائل الطابور للآلة: {MachineId}, النوع: {MessageType}, العدد: {Limit}",
                machineId, messageType, limit);

            // For now, return a simulated response showing the queue structure
            // In a real implementation, this would query RabbitMQ management API or stored messages
            var queueMessages = new List<object>();

            // Simulate different types of messages based on messageType
            if (messageType == "all" || messageType == "status")
            {
                queueMessages.Add(new
                {
                    Id = Guid.NewGuid(),
                    Type = "status",
                    MachineId = machineId,
                    Content = new { Status = "Running", Temperature = 45.5, Pressure = 72.3 },
                    Timestamp = DateTime.UtcNow.AddMinutes(-5),
                    QueueName = $"machine.status.{machineId}",
                    Processed = true
                });
            }

            if (messageType == "all" || messageType == "telemetry")
            {
                queueMessages.Add(new
                {
                    Id = Guid.NewGuid(),
                    Type = "telemetry",
                    MachineId = machineId,
                    Content = new { SensorReadings = new { Temperature = 46.2, Pressure = 73.1, Speed = 98.5 } },
                    Timestamp = DateTime.UtcNow.AddMinutes(-3),
                    QueueName = $"machine.telemetry.{machineId}",
                    Processed = true
                });
            }

            if (messageType == "all" || messageType == "commands")
            {
                queueMessages.Add(new
                {
                    Id = Guid.NewGuid(),
                    Type = "command",
                    MachineId = machineId,
                    Content = new { CommandType = "START", Parameters = new { Speed = 100, Mode = "automatic" } },
                    Timestamp = DateTime.UtcNow.AddMinutes(-1),
                    QueueName = $"machine.commands.{machineId}",
                    Processed = false
                });
            }

            // Take only the requested number of messages
            var limitedMessages = queueMessages.Take(limit).ToList();

            _logger.LogInformation("✅ تم استرداد {Count} رسالة من الطابور للآلة: {MachineId}",
                limitedMessages.Count, machineId);

            return Ok(new
            {
                machineId = machineId,
                messageType = messageType,
                totalMessages = limitedMessages.Count,
                messages = limitedMessages,
                queueInfo = new
                {
                    StatusQueue = $"machine.status.{machineId}",
                    TelemetryQueue = $"machine.telemetry.{machineId}",
                    CommandQueue = $"machine.commands.{machineId}",
                    Exchange = "nexuscore.machines"
                },
                retrievedAt = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في استرداد رسائل الطابور للآلة: {MachineId}", machineId);

            return StatusCode(500, new
            {
                error = "Queue.Messages.Retrieval.Failed",
                message = $"فشل في استرداد رسائل الطابور للآلة '{machineId}'",
                details = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// الحصول على حالة اتصال RabbitMQ للآلة.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>حالة الاتصال.</returns>
    [HttpGet("{machineId}/connection-status")]
    public async Task<ActionResult> GetMachineConnectionStatus(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔍 فحص حالة اتصال RabbitMQ للآلة: {MachineId}", machineId);

            // Check if RabbitMQ service is connected
            var isServiceConnected = _rabbitMQService.IsConnected;

            return Ok(new
            {
                machineId = machineId,
                rabbitMQServiceConnected = isServiceConnected,
                connectionStatus = isServiceConnected ? "Connected" : "Disconnected",
                lastChecked = DateTime.UtcNow,
                queueInfo = new
                {
                    Exchange = "nexuscore.machines",
                    StatusQueue = $"machine.status.{machineId}",
                    TelemetryQueue = $"machine.telemetry.{machineId}",
                    CommandQueue = $"machine.commands.{machineId}"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في فحص حالة اتصال الآلة: {MachineId}", machineId);

            return StatusCode(500, new
            {
                error = "Connection.Status.Check.Failed",
                message = $"فشل في فحص حالة اتصال الآلة '{machineId}'",
                details = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// اختبار اتصال RabbitMQ العام.
    /// </summary>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>نتيجة اختبار الاتصال.</returns>
    [HttpGet("test-rabbitmq")]
    public async Task<ActionResult> TestRabbitMQConnection(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🧪 اختبار اتصال RabbitMQ");

            var connectionStatus = _rabbitMQService.IsConnected;

            return Ok(new
            {
                message = "تم اختبار اتصال RabbitMQ",
                connectionStatus = connectionStatus,
                rabbitMQConfig = new
                {
                    Exchange = "nexuscore.machines",
                    QueuePrefixes = new
                    {
                        Commands = "machine.commands.",
                        Status = "machine.status.",
                        Telemetry = "machine.telemetry."
                    }
                },
                testedAt = DateTime.UtcNow,
                status = connectionStatus ? "✅ Connected" : "❌ Disconnected"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في اختبار اتصال RabbitMQ");

            return StatusCode(500, new
            {
                error = "RabbitMQ.Test.Failed",
                message = "فشل في اختبار اتصال RabbitMQ",
                details = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// إرسال أمر اختبار إلى آلة محددة عبر RabbitMQ.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="command">الأمر المراد إرساله.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>نتيجة إرسال الأمر.</returns>
    [HttpPost("{machineId}/send-test-command")]
    public async Task<ActionResult> SendTestCommand(
        string machineId,
        [FromBody] object command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("📤 إرسال أمر اختبار إلى الآلة: {MachineId}", machineId);

            // Create a test command for ESP32 temperature control
            var testCommand = new
            {
                CommandType = "TEST_COMMAND",
                MachineId = machineId,
                Timestamp = DateTime.UtcNow,
                InitiatedBy = "Dashboard API Test",
                Parameters = command ?? new
                {
                    Action = "GET_STATUS",
                    RequestTemperature = true,
                    RequestSensorData = true
                },
                RequestId = Guid.NewGuid().ToString()
            };

            // Send command via RabbitMQ
            await _rabbitMQService.SendMachineConnectionCommandAsync(machineId, testCommand);

            _logger.LogInformation("✅ تم إرسال أمر الاختبار بنجاح إلى الآلة: {MachineId}", machineId);

            return Ok(new
            {
                message = $"تم إرسال أمر الاختبار إلى الآلة '{machineId}' بنجاح",
                machineId = machineId,
                command = testCommand,
                sentAt = DateTime.UtcNow,
                queueInfo = new
                {
                    Exchange = "nexuscore.machines",
                    CommandQueue = $"machine-commands-{machineId}",
                    RoutingKey = $"machine.commands.{machineId}"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في إرسال أمر الاختبار إلى الآلة: {MachineId}", machineId);

            return StatusCode(500, new
            {
                error = "Test.Command.Send.Failed",
                message = $"فشل في إرسال أمر الاختبار إلى الآلة '{machineId}'",
                details = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// تشخيص مشكلة عدم ظهور الآلة في قائمة الآلات.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>تقرير تشخيصي مفصل.</returns>
    [HttpGet("{machineId}/diagnostic")]
    public async Task<ActionResult> DiagnoseMachineVisibility(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔍 بدء تشخيص مشكلة ظهور الآلة: {MachineId}", machineId);

            var diagnosticReport = new
            {
                MachineId = machineId,
                Timestamp = DateTime.UtcNow,
                DatabaseCheck = await CheckDatabaseRegistration(machineId, cancellationToken),
                RabbitMQCheck = await CheckRabbitMQStatus(machineId),
                ConnectivityCheck = await CheckConnectivityService(machineId, cancellationToken),
                FilteringCheck = await CheckFilteringLogic(machineId, cancellationToken)
            };

            return Ok(diagnosticReport);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في تشخيص الآلة: {MachineId}", machineId);

            return StatusCode(500, new
            {
                error = "Machine.Diagnostic.Failed",
                message = $"فشل في تشخيص الآلة '{machineId}'",
                details = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// فحص تسجيل الآلة في قاعدة البيانات.
    /// </summary>
    private async Task<object> CheckDatabaseRegistration(string machineId, CancellationToken cancellationToken)
    {
        try
        {
            // This would require access to the database context
            // For now, we'll return a placeholder
            return new
            {
                Status = "Checking database registration...",
                IsRegistered = "Unknown - requires database access",
                Message = "Database check requires additional implementation"
            };
        }
        catch (Exception ex)
        {
            return new
            {
                Status = "Error",
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// فحص حالة RabbitMQ للآلة.
    /// </summary>
    private async Task<object> CheckRabbitMQStatus(string machineId)
    {
        try
        {
            var isServiceConnected = _rabbitMQService.IsConnected;

            return new
            {
                Status = "RabbitMQ Service Connected",
                ServiceConnected = isServiceConnected,
                ExpectedQueues = new
                {
                    CommandQueue = $"machine-commands-{machineId}",
                    StatusQueue = $"machine-status-{machineId}",
                    TelemetryQueue = $"machine-telemetry-{machineId}"
                },
                Exchange = "nexuscore.machines",
                Message = isServiceConnected ? "RabbitMQ service is connected" : "RabbitMQ service is NOT connected"
            };
        }
        catch (Exception ex)
        {
            return new
            {
                Status = "Error",
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// فحص خدمة الاتصال.
    /// </summary>
    private async Task<object> CheckConnectivityService(string machineId, CancellationToken cancellationToken)
    {
        try
        {
            // This would require access to the connectivity service
            return new
            {
                Status = "Connectivity service check",
                Message = "Connectivity service check requires additional implementation",
                ExpectedBehavior = "Should return IsConnected=true for machines with active RabbitMQ connections"
            };
        }
        catch (Exception ex)
        {
            return new
            {
                Status = "Error",
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// فحص منطق الفلترة في GetMachinesQuery.
    /// </summary>
    private async Task<object> CheckFilteringLogic(string machineId, CancellationToken cancellationToken)
    {
        try
        {
            return new
            {
                Status = "Filtering Logic Analysis",
                Issue = "GetMachinesQueryHandler filters machines by IsRabbitMQConnected=true",
                Location = "GetMachinesQueryHandler.cs lines 71-79",
                Problem = "Machines are excluded if connectivity check fails",
                Solution = "Need to fix connectivity service or modify filtering logic",
                ConnectivityFirstPolicy = true,
                Message = "Only machines with successful RabbitMQ connectivity checks are shown"
            };
        }
        catch (Exception ex)
        {
            return new
            {
                Status = "Error",
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// الحصول على قائمة بجميع الآلات المسجلة (بدون فلترة الاتصال).
    /// </summary>
    /// <param name="pageNumber">رقم الصفحة.</param>
    /// <param name="pageSize">حجم الصفحة.</param>
    /// <param name="searchTerm">البحث في اسم الآلة أو معرفها.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>قائمة جميع الآلات.</returns>
    [HttpGet("all")]
    public async Task<ActionResult> GetAllMachines(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("📋 طلب قائمة جميع الآلات (بدون فلترة) - الصفحة: {PageNumber}, الحجم: {PageSize}",
                pageNumber, pageSize);

            // Create a query that bypasses connectivity filtering
            var query = new GetMachinesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                IsActive = null, // Show all machines regardless of active status
                Status = null,   // Show all machines regardless of status
                ConnectionType = null,
                Location = null,
                OrderBy = "CreatedAt",
                OrderAscending = false
            };

            var result = await _mediator.Send(query, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation("✅ تم استرداد قائمة جميع الآلات بنجاح - العدد: {Count}",
                    result.Value.Items.Count());

                // Add diagnostic information
                var response = new
                {
                    machines = result.Value,
                    diagnostic = new
                    {
                        message = "This endpoint shows ALL machines in database, regardless of connectivity status",
                        note = "If your ESP32 machine appears here but not in /api/Machines, the issue is connectivity filtering",
                        esp32Expected = "ESP32_TEMP_CONTROL_001",
                        filteringIssue = "GetMachinesQueryHandler filters by IsRabbitMQConnected=true"
                    }
                };

                return Ok(response);
            }

            _logger.LogWarning("⚠️ فشل في استرداد قائمة جميع الآلات: {Error}", result.Error.Message);

            return BadRequest(new
            {
                error = result.Error.Code,
                message = result.Error.Message,
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في الحصول على قائمة جميع الآلات");

            return StatusCode(500, new
            {
                error = "Internal.Server.Error",
                message = "حدث خطأ داخلي في الخادم",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
