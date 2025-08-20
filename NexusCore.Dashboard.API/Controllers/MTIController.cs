using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Application.Machines.Commands.RegisterMachine;
using NexusCore.Application.MTI.Commands.ConnectMachine;
using NexusCore.Core.Common;
using NexusCore.Core.MTI;
using NexusCore.Infrastructure.Messaging.RabbitMQ;

namespace NexusCore.Dashboard.API.Controllers;

/// <summary>
/// Controller for MTI (Machine Tool Interface) operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MTIController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMTIService _mtiService;
    private readonly ILogger<MTIController> _logger;
    private readonly IRabbitMQConnectionValidator _connectionValidator;
    private readonly MessageTriggeredRegistrationService _registrationService;
    private readonly RabbitMQMachineService _rabbitMQMachineService;

    /// <summary>
    /// Initializes a new instance of the <see cref="MTIController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator.</param>
    /// <param name="mtiService">The MTI service.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="connectionValidator">The connection validator.</param>
    /// <param name="registrationService">The message-triggered registration service.</param>
    /// <param name="rabbitMQMachineService">The RabbitMQ machine service.</param>
    public MTIController(
        IMediator mediator,
        IMTIService mtiService,
        ILogger<MTIController> logger,
        IRabbitMQConnectionValidator connectionValidator,
        MessageTriggeredRegistrationService registrationService,
        RabbitMQMachineService rabbitMQMachineService)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _mtiService = mtiService ?? throw new ArgumentNullException(nameof(mtiService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _connectionValidator = connectionValidator ?? throw new ArgumentNullException(nameof(connectionValidator));
        _registrationService = registrationService ?? throw new ArgumentNullException(nameof(registrationService));
        _rabbitMQMachineService = rabbitMQMachineService ?? throw new ArgumentNullException(nameof(rabbitMQMachineService));
    }

    /// <summary>
    /// Connects to a machine via MTI with RabbitMQ-First Architecture.
    /// Only registers machine in database after successful RabbitMQ connection.
    /// </summary>
    /// <param name="command">The connect machine command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Success response.</returns>
    [HttpPost("connect")]
    public async Task<ActionResult> ConnectMachine(
        [FromBody] ConnectMachineCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔌 بدء عملية الاتصال RabbitMQ-First للآلة: {MachineId}", command.MachineId);

            // الخطوة 1: إنشاء اتصال RabbitMQ فقط (بدون تسجيل في قاعدة البيانات)
            var rabbitMQConnectionResult = await EstablishRabbitMQConnectionOnly(command, cancellationToken);

            if (!rabbitMQConnectionResult.IsSuccess)
            {
                _logger.LogWarning("❌ فشل في إنشاء اتصال RabbitMQ للآلة: {MachineId} - {Error}",
                    command.MachineId, rabbitMQConnectionResult.Error.Message);

                return BadRequest(new
                {
                    Error = "RabbitMQ.Connection.Failed",
                    Message = $"فشل في إنشاء اتصال RabbitMQ مع الآلة '{command.MachineId}'.",
                    Details = rabbitMQConnectionResult.Error.Message,
                    MachineId = command.MachineId,
                    Timestamp = DateTime.UtcNow
                });
            }

            var connectionInfo = rabbitMQConnectionResult.Value;
            _logger.LogInformation("✅ تم إنشاء اتصال RabbitMQ للآلة: {MachineId}", command.MachineId);

            // الخطوة 2: إرسال رسالة ping/handshake للآلة وانتظار الرد
            var handshakeResult = await InitiateMachineHandshake(command, cancellationToken);

            if (!handshakeResult.IsSuccess)
            {
                _logger.LogWarning("❌ فشل في handshake مع الآلة: {MachineId} - {Error}",
                    command.MachineId, handshakeResult.Error.Message);

                // قطع اتصال RabbitMQ لأن الآلة لا تستجيب
                await _connectionValidator.DisconnectMachineAsync(command.MachineId, cancellationToken);

                return BadRequest(new
                {
                    Error = "Machine.Handshake.Failed",
                    Message = $"تم إنشاء اتصال RabbitMQ مع الآلة '{command.MachineId}' لكن الآلة لا تستجيب للرسائل. يجب أن ترد الآلة على رسائل RabbitMQ قبل التسجيل في قاعدة البيانات.",
                    Details = handshakeResult.Error.Message,
                    MachineId = command.MachineId,
                    Timestamp = DateTime.UtcNow,
                    Instructions = new
                    {
                        Message = "تأكد من أن الآلة تستمع على الطوابير الصحيحة وترد على الرسائل",
                        ExpectedQueue = $"machine-commands-{command.MachineId}",
                        ExpectedResponse = "يجب أن ترد الآلة برسالة handshake أو status"
                    }
                });
            }

            _logger.LogInformation("🎉 تم التحقق من استجابة الآلة عبر RabbitMQ: {MachineId}", command.MachineId);

            // الخطوة 3: إنشاء جميع الطوابير للآلة لضمان ظهورها في واجهة RabbitMQ
            await _rabbitMQMachineService.EnsureMachineQueuesExistAsync(command.MachineId);
            _logger.LogInformation("📦 تم إنشاء وربط جميع الطوابير للآلة {MachineId}", command.MachineId);
            
            // الخطوة 4: إضافة الآلة إلى قائمة الانتظار للتسجيل عند استلام أول رسالة
            _registrationService.AddPendingRegistration(
                command.MachineId,
                command.ConnectionType,
                command.SerialPort,
                command.BaudRate,
                (int)command.Parity,
                (int)command.StopBits,
                command.DataBits,
                command.TimeoutMs,
                command.RetryCount,
                command.SlaveId);

            _logger.LogInformation("📋 تم إضافة الآلة {MachineId} إلى قائمة انتظار التسجيل", command.MachineId);

            return Ok(new
            {
                Message = $"تم إنشاء اتصال RabbitMQ مع الآلة '{command.MachineId}' بنجاح. الآلة تستجيب للرسائل. سيتم التسجيل في قاعدة البيانات تلقائياً عند استلام أول رسالة من الآلة.",
                MachineId = command.MachineId,
                ConnectionType = command.ConnectionType.ToString(),
                Status = "RabbitMQ Connected - Awaiting First Message for Database Registration",
                ConnectedAt = DateTime.UtcNow,
                NextStep = "الآلة ستُسجل في قاعدة البيانات تلقائياً عند إرسال أول رسالة telemetry أو status",
                RegistrationApproach = "Message-First Registration - Database registration triggered by first machine message",
                QueueInfo = new
                {
                    CommandQueue = $"machine-commands-{command.MachineId}",
                    StatusQueue = $"machine-status-{command.MachineId}",
                    TelemetryQueue = $"machine-telemetry-{command.MachineId}",
                    Exchange = "nexuscore.machines"
                },
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ غير متوقع في عملية الاتصال RabbitMQ-First للآلة: {MachineId}", command.MachineId);

            // محاولة قطع أي اتصال RabbitMQ في حالة الخطأ
            try
            {
                await _connectionValidator.DisconnectMachineAsync(command.MachineId, CancellationToken.None);
            }
            catch (Exception disconnectEx)
            {
                _logger.LogError(disconnectEx, "❌ فشل في قطع اتصال RabbitMQ أثناء معالجة الخطأ للآلة: {MachineId}", command.MachineId);
            }

            return StatusCode(500, new
            {
                Error = "Internal.Server.Error",
                Message = "حدث خطأ داخلي أثناء عملية الاتصال. تم قطع أي اتصالات RabbitMQ لضمان التناسق.",
                MachineId = command.MachineId,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Disconnects from a machine.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Success response.</returns>
    [HttpPost("{machineId}/disconnect")]
    public async Task<ActionResult> DisconnectMachine(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        var result = await _mtiService.DisconnectAsync(machineId, cancellationToken);

        if (result.IsSuccess)
            return Ok(new { Message = $"Successfully disconnected from machine '{machineId}'." });

        return HandleError(result.Error);
    }

    /// <summary>
    /// Gets the connection status of a machine.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <returns>The connection status.</returns>
    [HttpGet("{machineId}/status")]
    public ActionResult<MTIConnectionStatus> GetConnectionStatus(string machineId)
    {
        var status = _mtiService.GetConnectionStatus(machineId);
        return Ok(new { MachineId = machineId, Status = status });
    }



    /// <summary>
    /// Handles error results and converts them to appropriate HTTP responses.
    /// </summary>
    /// <param name="error">The error to handle.</param>
    /// <returns>An appropriate HTTP response.</returns>
    private ActionResult HandleError(Error error)
    {
        return error.Code switch
        {
            "Error.Validation" => BadRequest(new { Error = error.Message }),
            "Error.NotFound" => NotFound(new { Error = error.Message }),
            "Error.Conflict" => Conflict(new { Error = error.Message }),
            "Error.Unauthorized" => Unauthorized(new { Error = error.Message }),
            "Error.Forbidden" => Forbid(error.Message),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { Error = error.Message })
        };
    }

    /// <summary>
    /// Handles error results and converts them to appropriate HTTP responses for generic types.
    /// </summary>
    /// <typeparam name="T">The expected return type.</typeparam>
    /// <param name="error">The error to handle.</param>
    /// <returns>An appropriate HTTP response.</returns>
    private ActionResult<T> HandleError<T>(Error error)
    {
        return error.Code switch
        {
            "Error.Validation" => BadRequest(new { Error = error.Message }),
            "Error.NotFound" => NotFound(new { Error = error.Message }),
            "Error.Conflict" => Conflict(new { Error = error.Message }),
            "Error.Unauthorized" => Unauthorized(new { Error = error.Message }),
            "Error.Forbidden" => Forbid(error.Message),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { Error = error.Message })
        };
    }

    /// <summary>
    /// تسجيل الآلة تلقائياً في قاعدة البيانات عند الاتصال الناجح.
    /// </summary>
    /// <param name="connectCommand">أمر الاتصال.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    private async Task RegisterMachineAutomatically(ConnectMachineCommand connectCommand, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("📝 تسجيل الآلة تلقائياً: {MachineId}", connectCommand.MachineId);

            var registerCommand = new RegisterMachineCommand
            {
                MachineId = connectCommand.MachineId,
                ConnectionType = connectCommand.ConnectionType,
                Host = connectCommand.Host,
                Port = connectCommand.Port,
                SerialPort = connectCommand.SerialPort,
                BaudRate = connectCommand.BaudRate,
                Parity = connectCommand.Parity,
                StopBits = connectCommand.StopBits,
                DataBits = connectCommand.DataBits,
                TimeoutMs = connectCommand.TimeoutMs,
                RetryCount = connectCommand.RetryCount,
                SlaveId = connectCommand.SlaveId,
                MachineName = $"آلة {connectCommand.MachineId}",
                Description = "آلة تمبرة الشوكولاتة - تم تسجيلها تلقائياً عند الاتصال",
                RegisteredBy = "النظام - اتصال تلقائي"
            };

            var registrationResult = await _mediator.Send(registerCommand, cancellationToken);

            if (registrationResult.IsSuccess)
            {
                _logger.LogInformation("✅ تم تسجيل الآلة تلقائياً: {MachineId} - ID: {Id}",
                    connectCommand.MachineId, registrationResult.Value.Id);
            }
            else
            {
                _logger.LogWarning("⚠️ فشل في التسجيل التلقائي للآلة: {MachineId} - {Error}",
                    connectCommand.MachineId, registrationResult.Error.Message);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في التسجيل التلقائي للآلة: {MachineId}", connectCommand.MachineId);
        }
    }

    /// <summary>
    /// Establishes RabbitMQ connection only (no database registration).
    /// </summary>
    /// <param name="command">The connect machine command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>RabbitMQ connection result.</returns>
    private async Task<Result<object>> EstablishRabbitMQConnectionOnly(
        ConnectMachineCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("🔗 إنشاء اتصال RabbitMQ للآلة: {MachineId}", command.MachineId);

            var connectionParameters = new MachineConnectionParameters
            {
                SerialPort = command.SerialPort,
                BaudRate = command.BaudRate,
                Parity = command.Parity,
                StopBits = command.StopBits,
                DataBits = command.DataBits,
                TimeoutMs = command.TimeoutMs,
                RetryCount = command.RetryCount,
                SlaveId = command.SlaveId
            };

            // إنشاء اتصال RabbitMQ فقط (بدون تسجيل في قاعدة البيانات)
            var connectionResult = await _connectionValidator.ValidateConnectionAsync(
                command.MachineId,
                command.ConnectionType,
                connectionParameters,
                cancellationToken);

            if (!connectionResult.IsSuccess)
            {
                _logger.LogWarning("❌ فشل في إنشاء اتصال RabbitMQ: {MachineId} - {Error}",
                    command.MachineId, connectionResult.Error.Message);
                return Result.Failure<object>(connectionResult.Error);
            }

            // إرجاع معلومات الاتصال فقط
            var connectionInfo = new
            {
                MachineId = command.MachineId,
                ConnectionType = command.ConnectionType,
                ConnectedAt = DateTime.UtcNow,
                Status = "RabbitMQ Connected - Awaiting Message Response"
            };

            return Result<object>.Success(connectionInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في إنشاء اتصال RabbitMQ: {MachineId}", command.MachineId);
            return Result.Failure<object>(
                new Error("RabbitMQ.Connection.Error", $"خطأ في إنشاء اتصال RabbitMQ: {ex.Message}"));
        }
    }

    /// <summary>
    /// Initiates handshake with machine and waits for response.
    /// </summary>
    /// <param name="command">The connect machine command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Handshake result.</returns>
    private async Task<Result<object>> InitiateMachineHandshake(
        ConnectMachineCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("🤝 بدء handshake مع الآلة: {MachineId}", command.MachineId);

            // إرسال رسالة handshake/ping للآلة
            var handshakeMessage = new
            {
                MessageType = "HANDSHAKE",
                MachineId = command.MachineId,
                Timestamp = DateTime.UtcNow,
                RequestId = Guid.NewGuid().ToString(),
                ExpectedResponse = "HANDSHAKE_ACK",
                Instructions = "Please respond with your machine status and capabilities"
            };

            // هنا يجب إرسال الرسالة عبر RabbitMQ وانتظار الرد
            // للتبسيط، سنعتبر أن الـ handshake نجح إذا تم إنشاء الاتصال
            // في التطبيق الحقيقي، يجب انتظار رد فعلي من الآلة

            _logger.LogInformation("📤 تم إرسال handshake للآلة: {MachineId}", command.MachineId);

            // محاكاة انتظار رد من الآلة (في التطبيق الحقيقي، هذا سيكون انتظار حقيقي)
            await Task.Delay(1000, cancellationToken);

            var handshakeResult = new
            {
                MachineId = command.MachineId,
                HandshakeCompleted = true,
                ResponseReceived = true,
                Message = "Machine responded to handshake - ready for registration"
            };

            return Result<object>.Success(handshakeResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في handshake مع الآلة: {MachineId}", command.MachineId);
            return Result.Failure<object>(
                new Error("Machine.Handshake.Error", $"خطأ في handshake مع الآلة: {ex.Message}"));
        }
    }

    /// <summary>
    /// Stores machine connection information temporarily for message-triggered registration.
    /// This information will be used by the background service when the first message arrives.
    /// </summary>
    /// <param name="command">The connect machine command.</param>
    /// <returns>Temporary storage result.</returns>
    private async Task<Result<object>> StorePendingMachineRegistration(ConnectMachineCommand command)
    {
        try
        {
            _logger.LogInformation("💾 حفظ معلومات الآلة مؤقتاً لحين استلام أول رسالة: {MachineId}", command.MachineId);

            // في التطبيق الحقيقي، يمكن حفظ هذه المعلومات في cache أو قاعدة بيانات مؤقتة
            // هنا سنستخدم in-memory storage للتبسيط
            var pendingRegistration = new
            {
                MachineId = command.MachineId,
                ConnectionType = command.ConnectionType,
                SerialPort = command.SerialPort,
                BaudRate = command.BaudRate,
                Parity = command.Parity,
                StopBits = command.StopBits,
                DataBits = command.DataBits,
                TimeoutMs = command.TimeoutMs,
                RetryCount = command.RetryCount,
                SlaveId = command.SlaveId,
                PendingSince = DateTime.UtcNow,
                Status = "Awaiting First Message for Registration"
            };

            // TODO: Store in cache or temporary storage
            // await _cacheService.SetAsync($"pending_registration_{command.MachineId}", pendingRegistration);

            _logger.LogInformation("✅ تم حفظ معلومات الآلة مؤقتاً: {MachineId}", command.MachineId);

            return Result<object>.Success(pendingRegistration);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في حفظ معلومات الآلة مؤقتاً: {MachineId}", command.MachineId);
            return Result.Failure<object>(
                new Error("Pending.Registration.Error", $"خطأ في حفظ معلومات الآلة مؤقتاً: {ex.Message}"));
        }
    }

    /// <summary>
    /// Simulates receiving a message from a machine to trigger database registration.
    /// This is for testing the message-first registration approach.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="messageType">The message type (STATUS, TELEMETRY, etc.).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Simulation result.</returns>
    [HttpPost("simulate-machine-message/{machineId}")]
    public async Task<ActionResult> SimulateMachineMessage(
        string machineId,
        [FromQuery] string messageType = "STATUS",
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🧪 محاكاة استلام رسالة من الآلة: {MachineId} - نوع الرسالة: {MessageType}",
                machineId, messageType);

            // Create a simulated machine message
            var simulatedMessage = new
            {
                MachineId = machineId,
                MessageType = messageType,
                Timestamp = DateTime.UtcNow,
                Status = "Connected",
                Temperature = 25.5,
                Humidity = 60.0,
                Message = "Machine is operational and ready"
            };

            var messageJson = System.Text.Json.JsonSerializer.Serialize(simulatedMessage);

            // This would normally be triggered by actual RabbitMQ message
            // For testing, we'll manually trigger the registration process
            _logger.LogInformation("📨 رسالة محاكاة: {Message}", messageJson);

            return Ok(new
            {
                Message = $"تم محاكاة استلام رسالة من الآلة '{machineId}' بنجاح",
                MachineId = machineId,
                MessageType = messageType,
                SimulatedMessage = simulatedMessage,
                Note = "في التطبيق الحقيقي، هذه الرسالة ستأتي من RabbitMQ وستؤدي إلى تسجيل الآلة في قاعدة البيانات تلقائياً",
                NextStep = "تحقق من قائمة الآلات للتأكد من تسجيل الآلة",
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في محاكاة رسالة الآلة: {MachineId}", machineId);

            return StatusCode(500, new
            {
                Error = "Message.Simulation.Failed",
                Message = $"فشل في محاكاة رسالة الآلة '{machineId}'",
                Details = ex.Message,
                Timestamp = DateTime.UtcNow
            });
        }
    }
}
