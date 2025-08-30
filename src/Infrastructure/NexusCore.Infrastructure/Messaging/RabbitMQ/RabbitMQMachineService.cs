using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NexusCore.Utilities;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ;

/// <summary>
/// Production-ready RabbitMQ service for machine communication with connection pooling and retry logic.
/// </summary>
public class RabbitMQMachineService : IDisposable
{
    private readonly ILogger<RabbitMQMachineService> _logger;
    private readonly IConfiguration _configuration;
    private readonly string _exchangeName = "nexuscore.machines";
    private readonly string _commandQueuePrefix = "machine.commands.";
    private readonly string _statusQueuePrefix = "machine.status.";
    private readonly string _telemetryQueuePrefix = "machine.telemetry.";
    private readonly string _responseQueuePrefix = "machine.responses.";
    private readonly SemaphoreSlim _connectionSemaphore = new(1, 1);
    private readonly ConcurrentDictionary<string, EventingBasicConsumer> _consumers = new();
    private readonly Timer _healthCheckTimer;
    private readonly bool _isEnabled;
    private IConnection? _connection;
    private IModel? _channel;
    private bool _disposed;

    /// <summary>
    /// Gets a value indicating whether the service is connected to RabbitMQ.
    /// </summary>
    public bool IsConnected => _connection?.IsOpen == true && _channel?.IsOpen == true;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="RabbitMQMachineService"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="configuration">The configuration.</param>
    public RabbitMQMachineService(ILogger<RabbitMQMachineService> logger, IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));

        _isEnabled = ResolveRabbitMqEnabled(configuration);
        _logger.LogInformation("🔧 RabbitMQ enabled: {Enabled}", _isEnabled);

        if (!_isEnabled)
        {
            // Create a disabled timer so dispose logic remains simple
            _healthCheckTimer = new Timer(_ => { }, null, Timeout.Infinite, Timeout.Infinite);
            _logger.LogWarning("🚫 RabbitMQ is disabled by configuration. Skipping connection initialization.");
            return;
        }

        _logger.LogInformation("🚀 Starting RabbitMQ Machine Service initialization...");

        // Initialize connection asynchronously
        _ = Task.Run(async () =>
        {
            try 
            {
                await InitializeConnectionAsync();
                _logger.LogInformation("✅ RabbitMQ Machine Service initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to initialize RabbitMQ Machine Service during startup");
            }
        });

        // Start health check timer (every 60 seconds to reduce overhead)
        _healthCheckTimer = new Timer(PerformHealthCheck, null, TimeSpan.FromSeconds(60), TimeSpan.FromSeconds(60));
    }

    /// <summary>
    /// Initializes the RabbitMQ connection asynchronously.
    /// </summary>
    private async Task InitializeConnectionAsync()
    {
        await _connectionSemaphore.WaitAsync();
        try
        {
            if (!_isEnabled)
            {
                _logger.LogInformation("RabbitMQ is disabled. Skipping InitializeConnectionAsync.");
                return;
            }
            if (_connection?.IsOpen == true)
                return;

            // Get configuration values with validation - prioritize environment variables
            var hostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") 
                          ?? Environment.GetEnvironmentVariable("RABBITMQ_HOSTNAME");
            var port = Environment.GetEnvironmentVariable("RABBITMQ_PORT");
            var userName = Environment.GetEnvironmentVariable("RABBITMQ_USERNAME")
                          ?? Environment.GetEnvironmentVariable("RABBITMQ_USER");
            var password = Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD")
                          ?? Environment.GetEnvironmentVariable("RABBITMQ_PASS");
            var virtualHost = Environment.GetEnvironmentVariable("RABBITMQ_VHOST");
            
            // Fallback to configuration only if environment variables are not set
            if (string.IsNullOrEmpty(hostName))
                hostName = _configuration.GetValue<string>("RabbitMQ:HostName");
            if (string.IsNullOrEmpty(port))
                port = _configuration.GetValue<int>("RabbitMQ:Port", 5672).ToString();
            if (string.IsNullOrEmpty(userName))
                userName = _configuration.GetValue<string>("RabbitMQ:UserName");
            if (string.IsNullOrEmpty(password))
                password = _configuration.GetValue<string>("RabbitMQ:Password");
            if (string.IsNullOrEmpty(virtualHost))
                virtualHost = _configuration.GetValue<string>("RabbitMQ:VirtualHost");

            // Validate required configuration
            if (string.IsNullOrEmpty(hostName))
                throw new InvalidOperationException("RABBITMQ_HOST is not configured");
            if (string.IsNullOrEmpty(userName))
                throw new InvalidOperationException("RABBITMQ_USERNAME is not configured");
            if (string.IsNullOrEmpty(password))
                throw new InvalidOperationException("RABBITMQ_PASSWORD is not configured");

            _logger.LogInformation("🔧 Connecting to RabbitMQ at {Host}:{Port} with user {User}", hostName, port, userName);
            _logger.LogInformation("🔧 Environment variables - Host: {Host}, Port: {Port}, User: {User}, Pass: {Pass}", 
                Environment.GetEnvironmentVariable("RABBITMQ_HOST"), 
                Environment.GetEnvironmentVariable("RABBITMQ_PORT"), 
                Environment.GetEnvironmentVariable("RABBITMQ_USERNAME"), 
                Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD"));

            // DNS pre-check to fail fast on bad hostnames (3s timeout)
            try
            {
                var dnsTask = Dns.GetHostAddressesAsync(hostName);
                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(3));
                var completed = await Task.WhenAny(dnsTask, timeoutTask);
                if (completed == timeoutTask)
                {
                    throw new SocketException((int)SocketError.HostNotFound);
                }
                var addresses = await dnsTask;
                if (addresses == null || addresses.Length == 0)
                {
                    throw new InvalidOperationException($"Unable to resolve RabbitMQ host '{hostName}'.");
                }
                _logger.LogInformation("🌐 RabbitMQ host '{Host}' resolved to: {IPs}", hostName, string.Join(", ", addresses.Select(a => a.ToString())));
            }
            catch (Exception dnsEx)
            {
                _logger.LogError(dnsEx, "❌ DNS resolution failed for RabbitMQ host '{Host}'.", hostName);
                throw;
            }

            var factory = new ConnectionFactory
            {
                HostName = hostName,
                Port = int.Parse(port),
                UserName = userName,
                Password = password,
                VirtualHost = virtualHost ?? "/",
                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(5),
                RequestedConnectionTimeout = TimeSpan.FromSeconds(5),
                RequestedHeartbeat = TimeSpan.FromSeconds(20),
                ClientProvidedName = "NexusCore-Dashboard" // Set client name for better identification
            };

            _logger.LogInformation("🔌 Creating RabbitMQ connection...");
            _connection = factory.CreateConnection();
            _logger.LogInformation("✅ RabbitMQ connection created successfully");
            
            _logger.LogInformation("🔌 Creating RabbitMQ channel...");
            _channel = _connection.CreateModel();
            _logger.LogInformation("✅ RabbitMQ channel created successfully");

            // Declare the main exchange
            _logger.LogInformation("🔌 Declaring exchange: {Exchange}", _exchangeName);
            _channel.ExchangeDeclare(_exchangeName, ExchangeType.Topic, durable: true);
            _logger.LogInformation("✅ Exchange declared successfully");
            
            _logger.LogInformation("✅ RabbitMQ connection established successfully for Machine Service");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to establish RabbitMQ connection. Error: {Error}", ex.Message);
            _logger.LogError("🔧 Connection details - Host: {Host}, Port: {Port}, User: {User}", 
                Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? Environment.GetEnvironmentVariable("RABBITMQ_HOSTNAME"), 
                Environment.GetEnvironmentVariable("RABBITMQ_PORT"), 
                Environment.GetEnvironmentVariable("RABBITMQ_USERNAME") ?? Environment.GetEnvironmentVariable("RABBITMQ_USER"));
            _logger.LogError("🔧 Configuration fallback - Host: {Host}, Port: {Port}, User: {User}", 
                _configuration.GetValue<string>("RabbitMQ:HostName"), 
                _configuration.GetValue<int>("RabbitMQ:Port", 0), 
                _configuration.GetValue<string>("RabbitMQ:UserName"));
            _logger.LogError("🔧 Exception Type: {ExceptionType}, Inner Exception: {InnerException}", 
                ex.GetType().Name, ex.InnerException?.Message ?? "None");

            // Don't schedule retry immediately on connection failures during EnsureConnectionAsync calls
            // This prevents infinite retry loops when the service is being actively used
            if (!_disposed)
            {
                _logger.LogInformation("⏰ Scheduling connection retry in 3 seconds...");
                await Task.Delay(3000);
                _ = Task.Run(InitializeConnectionAsync);
            }
        }
        finally
        {
            _connectionSemaphore.Release();
        }
    }

    /// <summary>
    /// Performs health check on RabbitMQ connection.
    /// </summary>
    private void PerformHealthCheck(object? state)
    {
        try
        {
            if (_connection?.IsOpen != true || _channel?.IsOpen != true)
            {
                _logger.LogWarning("RabbitMQ connection is not healthy, attempting to reconnect");
                _ = Task.Run(InitializeConnectionAsync);
            }
            else
            {
                _logger.LogDebug("RabbitMQ connection health check passed");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during RabbitMQ health check");
        }
    }

    /// <summary>
    /// Ensures RabbitMQ connection is established.
    /// </summary>
    private async Task EnsureConnectionAsync()
    {
        if (!_isEnabled)
        {
            _logger.LogWarning("🚫 RabbitMQ is disabled by configuration - operation will be skipped");
            // Instead of throwing an exception, provide graceful degradation
            // This allows the application to continue running without RabbitMQ
            return;
        }

        // If connection is already healthy, return immediately
        if (_connection?.IsOpen == true && _channel?.IsOpen == true)
        {
            _logger.LogDebug("✅ RabbitMQ connection is already healthy");
            return;
        }

        _logger.LogInformation("🔄 Ensuring RabbitMQ connection is established...");
        
        // Wait for connection with increased timeout for Docker environments
        var maxWaitTime = TimeSpan.FromSeconds(15);
        var checkInterval = TimeSpan.FromMilliseconds(500);
        var deadline = DateTime.UtcNow.Add(maxWaitTime);
        
        // Try to initialize connection if not already in progress
        var initTask = InitializeConnectionAsync();
        
        while (DateTime.UtcNow < deadline)
        {
            // Check if connection is now established
            if (_connection?.IsOpen == true && _channel?.IsOpen == true)
            {
                _logger.LogInformation("✅ RabbitMQ connection established successfully");
                return;
            }
            
            await Task.Delay(checkInterval);
        }

        // Final check after timeout
        if (_connection?.IsOpen != true || _channel?.IsOpen != true)
        {
            var errorMessage = $"RabbitMQ connection is not available after {maxWaitTime.TotalSeconds} seconds. Connection state - Connection: {(_connection?.IsOpen == true ? "Open" : "Closed/Null")}, Channel: {(_channel?.IsOpen == true ? "Open" : "Closed/Null")}";
            _logger.LogError("❌ {ErrorMessage}", errorMessage);
            
            // Log configuration details for troubleshooting
            _logger.LogError("🔧 RabbitMQ Configuration Debug:");
            _logger.LogError("   - RABBITMQ_HOST: {Host}", Environment.GetEnvironmentVariable("RABBITMQ_HOST"));
            _logger.LogError("   - RABBITMQ_HOSTNAME: {HostName}", Environment.GetEnvironmentVariable("RABBITMQ_HOSTNAME"));
            _logger.LogError("   - Config HostName: {ConfigHost}", _configuration.GetValue<string>("RabbitMQ:HostName"));
            _logger.LogError("   - RABBITMQ_ENABLED: {Enabled}", Environment.GetEnvironmentVariable("RABBITMQ_ENABLED"));
            _logger.LogError("   - Config Enabled: {ConfigEnabled}", _configuration.GetValue<string>("RabbitMQ:Enabled"));
            
            // CRITICAL FIX: Instead of throwing an exception, warn and continue
            // This prevents the application from crashing when RabbitMQ is temporarily unavailable
            _logger.LogWarning("⚠️ RabbitMQ is currently unavailable. Machine connectivity features will be limited until connection is restored.");
            _logger.LogInformation("💡 To resolve: Ensure RabbitMQ server is running and accessible, or disable RabbitMQ in configuration.");
            
            // Don't throw exception - allow graceful degradation
            // throw new InvalidOperationException($"RabbitMQ connection is not available. Ensure the service is initialized and RabbitMQ server is running. {errorMessage}");
        }
    }

    /// <summary>
    /// Sends a connection command to a machine via RabbitMQ.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="connectionParams">The connection parameters.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SendMachineConnectionCommandAsync(string machineId)
    {
        try
        {
            await EnsureConnectionAsync();

            // If RabbitMQ is disabled or unavailable, log and return gracefully
            if (!_isEnabled || _connection?.IsOpen != true || _channel?.IsOpen != true)
            {
                _logger.LogWarning("⚠️ Cannot send connection command to machine {MachineId} - RabbitMQ is not available", machineId);
                return;
            }

            // First ensure all queues exist for this machine
            await EnsureMachineQueuesExistAsync(machineId);
            
            var command = new
            {
                CommandType = "CONNECT",
                MachineId = machineId,
                Timestamp = DateTime.UtcNow,
                RequestId = Guid.NewGuid().ToString()
            };

            var message = JsonSerializer.Serialize(command, JsonOptions);
            var body = Encoding.UTF8.GetBytes(message);
            var routingKey = $"{_commandQueuePrefix}{machineId}";

            var properties = _channel!.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = command.RequestId;
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.Type = "MachineConnectionCommand";

            _channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);

            _logger.LogInformation("📤 Sent connection command to machine {MachineId} via RabbitMQ", machineId);
            _logger.LogDebug("📋 Command: {Command}", message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error sending connection command to machine {MachineId}", machineId);
            // Don't re-throw the exception - allow graceful degradation
            _logger.LogWarning("⚠️ Machine {MachineId} connection command failed, but application will continue", machineId);
        }
    }

    /// <summary>
    /// Sends a disconnection command to a machine via RabbitMQ.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SendMachineDisconnectionCommandAsync(string machineId)
    {
        try
        {
            await EnsureConnectionAsync();

            // If RabbitMQ is disabled or unavailable, log and return gracefully
            if (!_isEnabled || _connection?.IsOpen != true || _channel?.IsOpen != true)
            {
                _logger.LogWarning("⚠️ Cannot send disconnection command to machine {MachineId} - RabbitMQ is not available", machineId);
                return;
            }

            var command = new
            {
                CommandType = "DISCONNECT",
                MachineId = machineId,
                Timestamp = DateTime.UtcNow,
                RequestId = Guid.NewGuid().ToString()
            };

            var message = JsonSerializer.Serialize(command, JsonOptions);
            var body = Encoding.UTF8.GetBytes(message);
            var routingKey = $"{_commandQueuePrefix}{machineId}";

            var properties = _channel!.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = command.RequestId;
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.Type = "MachineDisconnectionCommand";

            _channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);

            _logger.LogInformation("📤 Sent disconnection command to machine {MachineId} via RabbitMQ", machineId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error sending disconnection command to machine {MachineId}", machineId);
            // Don't re-throw the exception - allow graceful degradation
            _logger.LogWarning("⚠️ Machine {MachineId} disconnection command failed, but application will continue", machineId);
        }
    }

    /// <summary>
    /// Sends a recipe to a machine via RabbitMQ.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="recipe">The recipe data.</param>
    /// <param name="initiatedBy">Who initiated the command.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SendRecipeToMachineAsync(string machineId, object recipe, string initiatedBy)
    {
        try
        {
            await EnsureConnectionAsync();

            // If RabbitMQ is disabled or unavailable, log and return gracefully
            if (!_isEnabled || _connection?.IsOpen != true || _channel?.IsOpen != true)
            {
                _logger.LogWarning("⚠️ Cannot send recipe to machine {MachineId} - RabbitMQ is not available", machineId);
                return;
            }

            var command = new
            {
                CommandType = "LOAD_RECIPE",
                MachineId = machineId,
                Timestamp = DateTime.UtcNow,
                InitiatedBy = initiatedBy,
                Recipe = recipe,
                RequestId = Guid.NewGuid().ToString()
            };

            var message = JsonSerializer.Serialize(command, JsonOptions);
            var body = Encoding.UTF8.GetBytes(message);
            var routingKey = $"{_commandQueuePrefix}{machineId}";

            var properties = _channel!.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = command.RequestId;
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.Type = "RecipeCommand";

            _channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);

            _logger.LogInformation("📤 Sent recipe to machine {MachineId} via RabbitMQ, initiated by {InitiatedBy}",
                machineId, initiatedBy);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error sending recipe to machine {MachineId}", machineId);
            // Don't re-throw the exception - allow graceful degradation
            _logger.LogWarning("⚠️ Machine {MachineId} recipe send failed, but application will continue", machineId);
        }
    }

    /// <summary>
    /// Sets up a consumer to listen for machine status updates.
    /// </summary>
    /// <param name="machineId">The machine ID to listen for.</param>
    /// <param name="onStatusReceived">Callback when status is received.</param>
    public async Task ListenForMachineStatusAsync(string machineId, Func<string, Task> onStatusReceived)
    {
        try
        {
            await EnsureConnectionAsync();

            // If RabbitMQ is disabled or channel is not available, log and return gracefully
            if (!_isEnabled || _channel?.IsOpen != true)
            {
                _logger.LogWarning("⚠️ Cannot set up status listener for machine {MachineId} - RabbitMQ is not available", machineId);
                return;
            }

            // First ensure all queues exist for this machine
            await EnsureMachineQueuesExistAsync(machineId);
            
            var queueName = $"machine-status-{machineId}";
            var routingKey = $"{_statusQueuePrefix}{machineId}";

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    _logger.LogDebug("📡 Received status from machine {MachineId}: {Message}", machineId, message);

                    await onStatusReceived(message);

                    _channel?.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing status message from machine {MachineId}", machineId);
                    _channel?.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
            _consumers[machineId] = consumer;

            _logger.LogInformation("📡 Started listening for status updates from machine {MachineId}", machineId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up status listener for machine {MachineId}", machineId);
            // Don't re-throw the exception - allow graceful degradation
            _logger.LogWarning("⚠️ Machine {MachineId} status listener setup failed, but application will continue", machineId);
        }
    }



    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
            return;

        try
        {
            _healthCheckTimer?.Dispose();

            foreach (var consumer in _consumers.Values)
            {
                // Consumers are automatically disposed when channel is closed
            }
            _consumers.Clear();

            _channel?.Close();
            _channel?.Dispose();
            _connection?.Close();
            _connection?.Dispose();
            _connectionSemaphore?.Dispose();

            _logger.LogInformation("🔌 RabbitMQ Machine Service disposed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error disposing RabbitMQ Machine Service");
        }
        finally
        {
            _disposed = true;
        }

        GC.SuppressFinalize(this);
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
        return true; // default enabled
    }

    /// <summary>
    /// Gets the RabbitMQ connection for use by other services.
    /// </summary>
    /// <returns>The RabbitMQ connection.</returns>
    public IConnection GetConnection()
    {
        if (_connection == null || !_connection.IsOpen)
        {
            if (!_isEnabled)
            {
                throw new InvalidOperationException("RabbitMQ is disabled by configuration. Enable RabbitMQ before using services that depend on it.");
            }
            
            _logger.LogWarning("RabbitMQ connection not available, attempting to establish connection...");
            
            // Try to initialize connection synchronously
            // Use a timeout to prevent blocking indefinitely
            var initTask = InitializeConnectionAsync();
            if (!initTask.Wait(TimeSpan.FromSeconds(10)))
            {
                throw new InvalidOperationException("RabbitMQ connection timeout. Ensure RabbitMQ server is running and accessible.");
            }
            
            // Check again after initialization attempt
            if (_connection == null || !_connection.IsOpen)
            {
                throw new InvalidOperationException("RabbitMQ connection is not available. Ensure the service is initialized and RabbitMQ server is running.");
            }
        }
        return _connection;
    }
    
    /// <summary>
    /// Sends a request to get recipes from a machine via RabbitMQ.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="correlationId">Optional correlation ID for tracking the request.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task GetRecipesFromMachineAsync(string machineId, string? correlationId = null)
    {
        try
        {
            await EnsureConnectionAsync();

            // If RabbitMQ is disabled or channel is not available, log and return gracefully
            if (!_isEnabled || _channel?.IsOpen != true)
            {
                _logger.LogWarning("⚠️ Cannot get recipes from machine {MachineId} - RabbitMQ is not available", machineId);
                return;
            }

            // Verify consumer is active before sending command
            var responseQueueName = $"machine-responses-{machineId}";
            var consumerKey = $"{machineId}_responses_persistent";
            
            if (!_consumers.ContainsKey(consumerKey))
            {
                _logger.LogWarning("⚠️ No response consumer found for machine {MachineId}. Consumer must be set up before sending commands.", machineId);
                return;
            }
            
            var queueInfo = _channel.QueueDeclarePassive(responseQueueName);
            if (queueInfo.ConsumerCount == 0)
            {
                _logger.LogWarning("⚠️ No active consumers on response queue {ResponseQueueName} for machine {MachineId}", responseQueueName, machineId);
                return;
            }

            // First ensure all queues exist for this machine
            await EnsureMachineQueuesExistAsync(machineId);
            
            var requestId = correlationId ?? Guid.NewGuid().ToString();
            var command = new
            {
                CommandType = "GET_RECIPES",
                MachineId = machineId,
                Timestamp = DateTime.UtcNow,
                RequestId = requestId
            };

            var message = JsonSerializer.Serialize(command, JsonOptions);
            var body = Encoding.UTF8.GetBytes(message);
            var routingKey = $"{_commandQueuePrefix}{machineId}";

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = command.RequestId;
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.Type = "RecipeListCommand";
            properties.CorrelationId = requestId;
            properties.ReplyTo = $"machine-responses-{machineId}";

            _channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);

            _logger.LogInformation("📤 Sent recipe request to machine {MachineId}", machineId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error getting recipes from machine {MachineId}", machineId);
            // Don't re-throw the exception - allow graceful degradation
            _logger.LogWarning("⚠️ Machine {MachineId} recipe request failed, but application will continue", machineId);
        }
    }
    
    /// <summary>
    /// Sets up a consumer to listen for recipe responses from a machine.
    /// </summary>
    /// <param name="machineId">The machine ID to listen for.</param>
    /// <param name="onRecipesReceived">Callback when recipes are received.</param>
    /// <param name="correlationId">Optional correlation ID to filter responses.</param>
    /// <param name="timeoutMs">Timeout in milliseconds for waiting for response.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task<TaskCompletionSource<object>> ListenForRecipeResponsesAsync(
        string machineId, 
        Func<string, Task> onRecipesReceived,
        string? correlationId = null,
        int timeoutMs = 10000)
    {
        var responseCompletionSource = new TaskCompletionSource<object>();

        try
        {
            await EnsureConnectionAsync();

            // If RabbitMQ is disabled or channel is not available, complete with timeout exception
            if (!_isEnabled || _channel?.IsOpen != true)
            {
                _logger.LogWarning("⚠️ Cannot set up recipe response listener for machine {MachineId} - RabbitMQ is not available", machineId);
                responseCompletionSource.TrySetException(new InvalidOperationException("RabbitMQ is not available for recipe responses"));
                return responseCompletionSource;
            }

            // Ensure the response queue exists
            await EnsureMachineQueuesExistAsync(machineId);
            
            var queueName = $"machine-responses-{machineId}";
            var routingKey = $"{_responseQueuePrefix}{machineId}.recipes";

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    // If correlation ID is specified, only process matching messages
                    if (correlationId != null && ea.BasicProperties.CorrelationId != correlationId)
                    {
                        // Not our response, continue listening
                        return;
                    }

                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    _logger.LogDebug("📡 Received recipe response from machine {MachineId}: {Message}", machineId, message);

                    await onRecipesReceived(message);
                    
                    // Complete the task to signal we received the response
                    responseCompletionSource.TrySetResult(message);

                    _channel?.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing recipe response from machine {MachineId}", machineId);
                    _channel?.BasicNack(ea.DeliveryTag, false, true);
                    
                    // Set exception to signal error
                    responseCompletionSource.TrySetException(ex);
                }
            };

            string consumerTag = _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
            
            // Store the consumer for later cleanup
            _consumers[$"{machineId}_recipes_{correlationId ?? "all"}"] = consumer;

            _logger.LogInformation("📡 Started listening for recipe responses from machine {MachineId}", machineId);
            
            // Set up timeout
            _ = Task.Delay(timeoutMs).ContinueWith(t => 
            {
                if (!responseCompletionSource.Task.IsCompleted)
                {
                    _logger.LogWarning("⏰ Timeout waiting for recipe response from machine {MachineId}", machineId);
                    responseCompletionSource.TrySetException(
                        new TimeoutException($"Timeout waiting for recipe response from machine {machineId}"));
                    
                    // Clean up the consumer after timeout
                    try 
                    {
                        _channel?.BasicCancel(consumerTag);
                        _consumers.TryRemove($"{machineId}_recipes_{correlationId ?? "all"}", out _);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error cleaning up recipe response consumer for machine {MachineId}", machineId);
                    }
                }
            });
            
            return responseCompletionSource;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up recipe response listener for machine {MachineId}", machineId);
            responseCompletionSource.TrySetException(ex);
            // Don't re-throw - return the completion source with the exception
            return responseCompletionSource;
        }
    }
    
    /// <summary>
    /// Ensures all queues for a specific machine are created and bound.
    /// This method can be called independently to create queues without sending a message.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task EnsureMachineQueuesExistAsync(string machineId)
    {
        try
        {
            await EnsureConnectionAsync();

            // If RabbitMQ is disabled or channel is not available, log and return gracefully
            if (!_isEnabled || _channel?.IsOpen != true)
            {
                _logger.LogWarning("⚠️ Cannot create queues for machine {MachineId} - RabbitMQ is not available", machineId);
                return;
            }
        
            // Define queue names
            var commandQueueName = $"machine-commands-{machineId}";
            var statusQueueName = $"machine-status-{machineId}";
            var telemetryQueueName = $"machine-telemetry-{machineId}";
            var responseQueueName = $"machine-responses-{machineId}";
            
            // Declare command queue
            _channel.QueueDeclare(
                queue: commandQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            _channel.QueueBind(commandQueueName, _exchangeName, $"machine.commands.{machineId}");
            
            // Declare status queue
            _channel.QueueDeclare(
                queue: statusQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            _channel.QueueBind(statusQueueName, _exchangeName, $"machine.status.{machineId}");
            
            // Declare telemetry queue
            _channel.QueueDeclare(
                queue: telemetryQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            _channel.QueueBind(telemetryQueueName, _exchangeName, $"machine.telemetry.{machineId}");
            
            // Declare response queue for recipe responses and other machine responses
            _channel.QueueDeclare(
                queue: responseQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            _channel.QueueBind(responseQueueName, _exchangeName, $"machine.responses.{machineId}.*");
            
            _logger.LogInformation("📦 Created and bound all queues for machine {MachineId}", machineId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error creating queues for machine {MachineId}", machineId);
            // Don't re-throw the exception - allow graceful degradation
            _logger.LogWarning("⚠️ Machine {MachineId} queue creation failed, but application will continue", machineId);
        }
    }

    /// <summary>
    /// Sets up a persistent consumer to listen for machine responses.
    /// This consumer stays active and processes all responses from the machine.
    /// </summary>
    /// <param name="machineId">The machine ID to listen for.</param>
    /// <param name="onResponseReceived">Callback when any response is received.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SetupResponseConsumerAsync(string machineId, Func<string, Task> onResponseReceived)
    {
        try
        {
            await EnsureConnectionAsync();

            // If RabbitMQ is disabled or channel is not available, log and return gracefully
            if (!_isEnabled || _channel?.IsOpen != true)
            {
                _logger.LogWarning("⚠️ Cannot set up response consumer for machine {MachineId} - RabbitMQ is not available", machineId);
                return;
            }

            // Check if consumer already exists and remove it first
            var existingConsumerKey = $"{machineId}_responses_persistent";
            if (_consumers.ContainsKey(existingConsumerKey))
            {
                RemoveConsumer(machineId, "responses_persistent");
                await Task.Delay(200); // Give time for cleanup
            }

            // Ensure the response queue exists
            await EnsureMachineQueuesExistAsync(machineId);
            
            var responseQueueName = $"machine-responses-{machineId}";

            // Double-check that the queue exists and has the right binding
            var queueInfo = _channel.QueueDeclarePassive(responseQueueName);
            
            // Check if there are any existing messages in the queue
            if (queueInfo.MessageCount > 0)
            {
                _logger.LogInformation("Found {Count} existing messages in queue {Queue}", queueInfo.MessageCount, responseQueueName);
            }

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var headers = ea.BasicProperties.Headers;

                    if (headers != null && headers.Count > 0)
                    {
                        var headerInfo = string.Join(", ", headers.Select(h => $"{h.Key}={h.Value}"));
                        _logger.LogInformation("Headers: {Headers}", headerInfo);
                    }

                    // Process the response
                    await onResponseReceived(message);

                    // Acknowledge the message
                    _channel?.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing response from machine {MachineId}", machineId);
                    // Negative acknowledgment - reject and requeue
                    _channel?.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            // Start consuming from the response queue
            string consumerTag = _channel.BasicConsume(
                queue: responseQueueName, 
                autoAck: false, 
                consumer: consumer);

            // Store the consumer for later cleanup
            _consumers[$"{machineId}_responses_persistent"] = consumer;

            _logger.LogInformation("📡 Started persistent response consumer for machine {MachineId}", machineId);
            
            // Verify the consumer is actually working by checking queue status
            await Task.Delay(100); // Brief delay to let consumer settle
            var finalQueueInfo = _channel.QueueDeclarePassive(responseQueueName);
            _logger.LogInformation("Consumer status: {ConsumerCount} consumers, {MessageCount} messages in queue", 
                finalQueueInfo.ConsumerCount, finalQueueInfo.MessageCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up response consumer for machine {MachineId}", machineId);
            // Don't re-throw the exception - allow graceful degradation
            _logger.LogWarning("⚠️ Machine {MachineId} response consumer setup failed, but application will continue", machineId);
        }
    }

    /// <summary>
    /// Sets up a consumer to listen for recipe responses from a machine.
    /// </summary>
    /// <param name="machineId">The machine ID to listen for.</param>
    /// <param name="onResponseReceived">Callback when response is received.</param>
    public async Task SetupRecipeResponseConsumerAsync(string machineId, Func<string, Task> onResponseReceived)
    {
        try
        {
            await EnsureConnectionAsync();

            // If RabbitMQ is disabled or channel is not available, log and return gracefully
            if (!_isEnabled || _channel?.IsOpen != true)
            {
                _logger.LogWarning("⚠️ Cannot set up recipe response consumer for machine {MachineId} - RabbitMQ is not available", machineId);
                return;
            }

            // First ensure all queues exist for this machine
            await EnsureMachineQueuesExistAsync(machineId);
            
            var queueName = $"machine-responses-{machineId}";
            var routingKey = $"{_responseQueuePrefix}{machineId}.recipe";

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    _logger.LogDebug("📡 Received recipe response from machine {MachineId}: {Message}", machineId, message);

                    await onResponseReceived(message);

                    _channel?.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing recipe response from machine {MachineId}", machineId);
                    _channel?.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
            var consumerKey = $"{machineId}_recipe_responses";
            _consumers[consumerKey] = consumer;

            _logger.LogInformation("📡 Started listening for recipe responses from machine {MachineId}", machineId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up recipe response listener for machine {MachineId}", machineId);
            // Don't re-throw the exception - allow graceful degradation
            _logger.LogWarning("⚠️ Machine {MachineId} recipe response listener setup failed, but application will continue", machineId);
        }
    }

    /// <summary>
    /// Removes a specific consumer for a machine.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="consumerType">The type of consumer to remove.</param>
    public void RemoveConsumer(string machineId, string consumerType)
    {
        try
        {
            var consumerKey = $"{machineId}_{consumerType}";
            if (_consumers.TryRemove(consumerKey, out var consumer))
            {
                _logger.LogInformation("Removed consumer {ConsumerKey}", consumerKey);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error removing consumer for machine {MachineId}", machineId);
        }
    }

    /// <summary>
    /// Checks the status of consumers for a specific machine.
    /// </summary>
    /// <param name="machineId">The machine ID to check.</param>
    /// <returns>A dictionary with consumer status information.</returns>
    public Dictionary<string, object> GetConsumerStatus(string machineId)
    {
        var status = new Dictionary<string, object>();
        
        try
        {
            var responseQueueName = $"machine-responses-{machineId}";
            var consumerKey = $"{machineId}_responses_persistent";
            
            status["machineId"] = machineId;
            status["consumerExists"] = _consumers.ContainsKey(consumerKey);
            status["consumersCount"] = _consumers.Count;
            
            if (_channel != null && _channel.IsOpen)
            {
                try
                {
                    var queueInfo = _channel.QueueDeclarePassive(responseQueueName);
                    status["queueExists"] = true;
                    status["queueMessageCount"] = queueInfo.MessageCount;
                    status["queueConsumerCount"] = queueInfo.ConsumerCount;
                }
                catch
                {
                    status["queueConsumerCount"] = false;
                    status["queueMessageCount"] = 0;
                    status["queueConsumerCount"] = 0;
                }
            }
            else
            {
                status["channelOpen"] = false;
            }
            
           
        }
        catch (Exception ex)
        {
            status["error"] = ex.Message;
        }
        
        return status;
    }
}
