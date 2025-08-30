using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Machines.Commands.RegisterMachine;
using NexusCore.Core.MTI;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ;

/// <summary>
/// Background service that registers machines in database only after receiving their first message.
/// Implements strict Message-First Registration approach.
/// </summary>
public class MessageTriggeredRegistrationService : BackgroundService, IDisposable
{
    private readonly ILogger<MessageTriggeredRegistrationService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private readonly ConcurrentDictionary<string, PendingMachineRegistration> _pendingRegistrations = new();
    private readonly SemaphoreSlim _processingLock = new(1, 1);
    private readonly bool _isEnabled;

    // RabbitMQ connection management
    private IConnection? _connection;
    private IModel? _channel;
    private readonly string _exchangeName = "nexuscore.machines";
    private readonly List<EventingBasicConsumer> _consumers = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="MessageTriggeredRegistrationService"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="serviceProvider">The service provider.</param>
    /// <param name="configuration">The configuration.</param>
    public MessageTriggeredRegistrationService(
        ILogger<MessageTriggeredRegistrationService> logger,
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _isEnabled = ResolveRabbitMqEnabled(configuration);
        _logger.LogInformation("🔧 Message-Triggered Registration RabbitMQ enabled: {Enabled}", _isEnabled);
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 Message-Triggered Registration Service started");

        try
        {
            if (!_isEnabled)
            {
                _logger.LogWarning("RabbitMQ is disabled by configuration. Skipping message-triggered registration listeners.");
                while (!stoppingToken.IsCancellationRequested)
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
                return;
            }

            // Initialize RabbitMQ connection
            InitializeRabbitMQConnection();

            // Set up listeners for machine messages that trigger registration
            await SetupMessageTriggeredRegistrationListeners(stoppingToken);

            // Keep the service running
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

                // Clean up expired pending registrations
                await CleanupExpiredPendingRegistrations();
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("🛑 Message-Triggered Registration Service stopping");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error in Message-Triggered Registration Service");
        }
        finally
        {
            await DisposeRabbitMQConnectionAsync();
        }
    }

    /// <summary>
    /// Initializes RabbitMQ connection and channel.
    /// </summary>
    private void InitializeRabbitMQConnection()
    {
        try
        {
            var hostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? _configuration.GetValue<string>("RabbitMQ:HostName") ?? "localhost";
            var port = int.Parse(Environment.GetEnvironmentVariable("RABBITMQ_PORT") ?? _configuration.GetValue<int>("RabbitMQ:Port", 5672).ToString());
            var userName = Environment.GetEnvironmentVariable("RABBITMQ_USERNAME") ?? _configuration.GetValue<string>("RabbitMQ:UserName") ?? "guest";
            var password = Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? _configuration.GetValue<string>("RabbitMQ:Password") ?? "guest";
            var vhost = Environment.GetEnvironmentVariable("RABBITMQ_VHOST") ?? _configuration.GetValue<string>("RabbitMQ:VirtualHost") ?? "/";

            _logger.LogInformation("🔧 Initializing RabbitMQ for Message-Triggered Registration at {Host}:{Port} as {User}", hostName, port, userName);

            // DNS pre-check with 3s timeout
            var dnsTask = Dns.GetHostAddressesAsync(hostName);
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(3));
            var completed = Task.WhenAny(dnsTask, timeoutTask).GetAwaiter().GetResult();
            if (completed == timeoutTask)
            {
                throw new SocketException((int)SocketError.HostNotFound);
            }
            var addresses = dnsTask.GetAwaiter().GetResult();
            if (addresses is null || addresses.Length == 0)
            {
                throw new InvalidOperationException($"Unable to resolve RabbitMQ host '{hostName}'.");
            }

            var factory = new ConnectionFactory()
            {
                HostName = hostName,
                Port = port,
                UserName = userName,
                Password = password,
                VirtualHost = vhost,
                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(5),
                RequestedConnectionTimeout = TimeSpan.FromSeconds(5),
                RequestedHeartbeat = TimeSpan.FromSeconds(20)
            };

            _connection = factory.CreateConnection("MessageTriggeredRegistration");
            _channel = _connection.CreateModel();

            // Declare the main exchange
            _channel.ExchangeDeclare(_exchangeName, ExchangeType.Topic, durable: true);

            _logger.LogInformation("✅ RabbitMQ connection established for Message-Triggered Registration Service");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to initialize RabbitMQ connection for Message-Triggered Registration Service");
            return;
        }
    }

    private static bool ResolveRabbitMqEnabled(IConfiguration configuration)
    {
        var env = Environment.GetEnvironmentVariable("RABBITMQ_ENABLED");
        if (!string.IsNullOrEmpty(env))
        {
            if (bool.TryParse(env, out var envBool)) return envBool;
            if (int.TryParse(env, out var envInt)) return envInt != 0;
            var lowered = env.ToLowerInvariant();
            if (lowered is "yes" or "y" or "on" or "true") return true;
            if (lowered is "no" or "n" or "off" or "false") return false;
        }
        var configValue = configuration.GetValue<string>("RabbitMQ:Enabled");
        if (!string.IsNullOrEmpty(configValue))
        {
            if (bool.TryParse(configValue, out var cfgBool)) return cfgBool;
            if (int.TryParse(configValue, out var cfgInt)) return cfgInt != 0;
        }
        return true;
    }

    /// <summary>
    /// Disposes RabbitMQ connection and channel.
    /// </summary>
    private async Task DisposeRabbitMQConnectionAsync()
    {
        try
        {
            foreach (var consumer in _consumers)
            {
                // Consumers are automatically disposed when channel is closed
            }
            _consumers.Clear();

            _channel?.Close();
            _channel?.Dispose();
            _connection?.Close();
            _connection?.Dispose();

            _logger.LogInformation("✅ RabbitMQ connection disposed for Message-Triggered Registration Service");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error disposing RabbitMQ connection");
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// Sets up listeners for machine messages that trigger database registration.
    /// </summary>
    private async Task SetupMessageTriggeredRegistrationListeners(CancellationToken cancellationToken)
    {
        await _processingLock.WaitAsync(cancellationToken);

        try
        {
            // Listen for status messages from machines
            await SetupStatusMessageListener();

            // Listen for telemetry messages from machines
            await SetupTelemetryMessageListener();

            // Listen for handshake acknowledgments from machines
            await SetupHandshakeAckListener();

            _logger.LogInformation("✅ Message-triggered registration listeners set up successfully");
        }
        finally
        {
            _processingLock.Release();
        }
    }

    /// <summary>
    /// Sets up listener for machine status messages.
    /// </summary>
    private async Task SetupStatusMessageListener()
    {
        try
        {
            if (_channel == null)
            {
                _logger.LogError("❌ RabbitMQ channel is not initialized");
                return;
            }

            // Set up consumer for all machine status messages
            var queueName = "message-triggered-registration-status";
            var routingKey = "machine.status.*";

            _channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueBind(queueName, _exchangeName, routingKey);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    _logger.LogInformation("📨 Received status message for registration processing");
                    _logger.LogDebug("📨 Status message content: {Message}", message);

                    await ProcessMachineMessage(message, "STATUS");

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing status message for registration");
                    _channel.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
            _consumers.Add(consumer);

            _logger.LogInformation("📡 Status message listener set up for registration triggering");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up status message listener");
        }
    }

    /// <summary>
    /// Sets up listener for machine telemetry messages.
    /// </summary>
    private async Task SetupTelemetryMessageListener()
    {
        try
        {
            if (_channel == null)
            {
                _logger.LogError("❌ RabbitMQ channel is not initialized");
                return;
            }

            // Set up consumer for all machine telemetry messages
            var queueName = "message-triggered-registration-telemetry";
            var routingKey = "machine.telemetry.*";

            _channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueBind(queueName, _exchangeName, routingKey);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    _logger.LogInformation("📨 Received telemetry message for registration processing");
                    _logger.LogDebug("📨 Telemetry message content: {Message}", message);

                    await ProcessMachineMessage(message, "TELEMETRY");

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing telemetry message for registration");
                    _channel.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
            _consumers.Add(consumer);

            _logger.LogInformation("📊 Telemetry message listener set up for registration triggering");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up telemetry message listener");
        }
    }

    /// <summary>
    /// Sets up listener for machine handshake acknowledgments.
    /// </summary>
    private async Task SetupHandshakeAckListener()
    {
        try
        {
            if (_channel == null)
            {
                _logger.LogError("❌ RabbitMQ channel is not initialized");
                return;
            }

            // Set up consumer for all machine handshake acknowledgments
            var queueName = "message-triggered-registration-handshake";
            var routingKey = "machine.commands.*";

            _channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueBind(queueName, _exchangeName, routingKey);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    _logger.LogInformation("📨 Received handshake message for registration processing");
                    _logger.LogDebug("📨 Handshake message content: {Message}", message);

                    await ProcessMachineMessage(message, "HANDSHAKE");

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing handshake message for registration");
                    _channel.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
            _consumers.Add(consumer);

            _logger.LogInformation("🤝 Handshake acknowledgment listener set up for registration triggering");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up handshake ack listener");
        }
    }

    /// <summary>
    /// Processes machine message and triggers registration if needed.
    /// </summary>
    private async Task ProcessMachineMessage(string message, string messageType)
    {
        try
        {
            _logger.LogInformation("📨 Processing machine message for registration: Type={MessageType}", messageType);
            _logger.LogDebug("📨 Message content: {Message}", message);

            // Parse the message to extract machine ID
            var machineId = ExtractMachineIdFromMessage(message);

            if (string.IsNullOrEmpty(machineId))
            {
                _logger.LogWarning("⚠️ Could not extract machine ID from message: {Message}", message);
                return;
            }

            _logger.LogInformation("🔍 Extracted machine ID: {MachineId} from {MessageType} message", machineId, messageType);

            // Check if this machine has pending registration
            if (_pendingRegistrations.TryGetValue(machineId, out var pendingRegistration))
            {
                _logger.LogInformation("🎯 First message received from machine {MachineId} - triggering database registration", machineId);

                // Trigger database registration
                await RegisterMachineInDatabase(pendingRegistration, message, messageType);

                // Remove from pending registrations
                _pendingRegistrations.TryRemove(machineId, out _);

                _logger.LogInformation("✅ Machine {MachineId} registration process completed", machineId);
            }
            else
            {
                _logger.LogDebug("📝 Message from machine {MachineId} - not in pending registrations (already registered or not connected via MTI)", machineId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error processing machine message for registration");
        }
    }

    /// <summary>
    /// Extracts machine ID from message content.
    /// </summary>
    private string? ExtractMachineIdFromMessage(string message)
    {
        try
        {
            // Try to parse as JSON and extract machine ID
            using var document = JsonDocument.Parse(message);

            if (document.RootElement.TryGetProperty("MachineId", out var machineIdElement))
            {
                return machineIdElement.GetString();
            }

            if (document.RootElement.TryGetProperty("machineId", out var machineIdElement2))
            {
                return machineIdElement2.GetString();
            }

            return null;
        }
        catch
        {
            // If not JSON, try to extract from string pattern
            // This is a fallback for non-JSON messages
            return null;
        }
    }

    /// <summary>
    /// Registers machine in database after receiving first message.
    /// </summary>
    private async Task RegisterMachineInDatabase(PendingMachineRegistration pendingRegistration, string firstMessage, string messageType)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            _logger.LogInformation("📝 Registering machine {MachineId} in database after receiving first {MessageType} message",
                pendingRegistration.MachineId, messageType);

            var registerCommand = new RegisterMachineCommand
            {
                //MachineId = pendingRegistration.MachineId,
                //MachineName = $"آلة {pendingRegistration.MachineId}",
                //Description = $"آلة تم تسجيلها تلقائياً بعد استلام أول رسالة {messageType} في {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}",
                //ConnectionType = pendingRegistration.ConnectionType,
                //SerialPort = pendingRegistration.SerialPort,
                //BaudRate = pendingRegistration.BaudRate,
                //Parity = pendingRegistration.Parity.HasValue ? (MTIParity?)pendingRegistration.Parity.Value : null,
                //StopBits = pendingRegistration.StopBits.HasValue ? (MTIStopBits?)pendingRegistration.StopBits.Value : null,
                //DataBits = pendingRegistration.DataBits.HasValue ? (byte?)pendingRegistration.DataBits.Value : null,
                //TimeoutMs = pendingRegistration.TimeoutMs,
                //RetryCount = pendingRegistration.RetryCount,
                //SlaveId = pendingRegistration.SlaveId.HasValue ? (byte?)pendingRegistration.SlaveId.Value : null,
                //RegisteredBy = $"النظام - Message-First Registration (أول رسالة: {messageType})"
            };

            var result = await mediator.Send(registerCommand);

            if (result.IsSuccess)
            {
                _logger.LogInformation("✅ تم تسجيل الآلة {MachineId} في قاعدة البيانات بنجاح بعد استلام أول رسالة - ID: {Id}",
                    pendingRegistration.MachineId, result.Value.registerMachineId);
            }
           
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ خطأ في تسجيل الآلة {MachineId} في قاعدة البيانات", pendingRegistration.MachineId);
        }
    }

    /// <summary>
    /// Adds a machine to pending registrations.
    /// </summary>
    public void AddPendingRegistration(string machineId, MTIConnectionType connectionType,
        string? serialPort = null, int? baudRate = null, int? parity = null,
        int? stopBits = null, int? dataBits = null, int? timeoutMs = null,
        int? retryCount = null, int? slaveId = null)
    {
        var pendingRegistration = new PendingMachineRegistration
        {
            MachineId = machineId,
            ConnectionType = connectionType,
            SerialPort = serialPort,
            BaudRate = baudRate,
            Parity = parity,
            StopBits = stopBits,
            DataBits = dataBits,
            TimeoutMs = timeoutMs,
            RetryCount = retryCount,
            SlaveId = slaveId,
            PendingSince = DateTime.UtcNow
        };

        _pendingRegistrations.TryAdd(machineId, pendingRegistration);
        _logger.LogInformation("Added machine {MachineId} to pending registrations", machineId);
    }
    public void AddPendingRegistration(string machineId)
    {
        var pendingRegistration = new PendingMachineRegistration
        {
            MachineId = machineId,

        };

        _pendingRegistrations.TryAdd(machineId, pendingRegistration);
        _logger.LogInformation("Added machine {MachineId} to pending registrations", machineId);
    }
    /// <summary>
    /// Cleans up expired pending registrations.
    /// </summary>
    private async Task CleanupExpiredPendingRegistrations()
    {
        try
        {
            var expiredThreshold = DateTime.UtcNow.AddMinutes(-30); // 30 minutes timeout
            var expiredMachines = _pendingRegistrations
                .Where(kvp => kvp.Value.PendingSince < expiredThreshold)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var machineId in expiredMachines)
            {
                if (_pendingRegistrations.TryRemove(machineId, out _))
                {
                    _logger.LogWarning("⏰ Removed expired pending registration for machine {MachineId}", machineId);
                }
            }

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error cleaning up expired pending registrations");
        }
    }

    /// <summary>
    /// Disposes the service and cleans up resources.
    /// </summary>
    public new void Dispose()
    {
        try
        {
            _processingLock?.Dispose();

            foreach (var consumer in _consumers)
            {
                // Consumers are automatically disposed when channel is closed
            }
            _consumers.Clear();

            _channel?.Close();
            _channel?.Dispose();
            _connection?.Close();
            _connection?.Dispose();

            _logger.LogInformation("✅ MessageTriggeredRegistrationService disposed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error disposing MessageTriggeredRegistrationService");
        }
        finally
        {
            base.Dispose();
        }
    }
}

/// <summary>
/// Represents a machine pending registration.
/// </summary>
public class PendingMachineRegistration
{
    public string MachineId { get; set; } = string.Empty;
    public MTIConnectionType ConnectionType { get; set; }
    public string? SerialPort { get; set; }
    public int? BaudRate { get; set; }
    public int? Parity { get; set; }
    public int? StopBits { get; set; }
    public int? DataBits { get; set; }
    public int? TimeoutMs { get; set; }
    public int? RetryCount { get; set; }
    public int? SlaveId { get; set; }
    public DateTime PendingSince { get; set; }
    public PendingMachineRegistration()
    {

    }
    public PendingMachineRegistration(string machineId)
    {
        MachineId = machineId;
    }
}
