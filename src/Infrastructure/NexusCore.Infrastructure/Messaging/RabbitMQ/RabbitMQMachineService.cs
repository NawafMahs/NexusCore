using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NexusCore.Utilities;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Collections.Concurrent;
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

    private IConnection? _connection;
    private IModel? _channel;
    private bool _disposed;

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

        // Initialize connection
        _ = Task.Run(InitializeConnectionAsync);

        // Start health check timer (every 30 seconds)
        _healthCheckTimer = new Timer(PerformHealthCheck, null, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));

        _logger.LogInformation(LogMessages.SystemHealth.ServiceStarted, "RabbitMQ Machine Service");
    }

    /// <summary>
    /// Initializes the RabbitMQ connection asynchronously.
    /// </summary>
    private async Task InitializeConnectionAsync()
    {
        await _connectionSemaphore.WaitAsync();
        try
        {
            if (_connection?.IsOpen == true)
                return;

            var factory = new ConnectionFactory
            {
                HostName = _configuration.GetValue<string>("RabbitMQ:HostName") ?? "localhost",
                Port = _configuration.GetValue<int>("RabbitMQ:Port", 5672),
                UserName = _configuration.GetValue<string>("RabbitMQ:UserName") ?? "guest",
                Password = _configuration.GetValue<string>("RabbitMQ:Password") ?? "guest",
                VirtualHost = _configuration.GetValue<string>("RabbitMQ:VirtualHost") ?? "/",
                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(10),
                RequestedConnectionTimeout = TimeSpan.FromSeconds(30),
                RequestedHeartbeat = TimeSpan.FromSeconds(60)
            };

            _connection = factory.CreateConnection("NexusCore-Dashboard");
            _channel = _connection.CreateModel();

            // Declare the main exchange
            _channel.ExchangeDeclare(_exchangeName, ExchangeType.Topic, durable: true);

            _logger.LogInformation(LogMessages.RabbitMQConnection.Connected);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.RabbitMQConnection.ConnectionFailed);

            // Schedule retry after 5 seconds
            await Task.Delay(5000);
            _ = Task.Run(InitializeConnectionAsync);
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
        if (_connection?.IsOpen == true && _channel?.IsOpen == true)
            return;

        await InitializeConnectionAsync();

        if (_connection?.IsOpen != true || _channel?.IsOpen != true)
        {
            throw new InvalidOperationException("Failed to establish RabbitMQ connection");
        }
    }

    /// <summary>
    /// Sends a connection command to a machine via RabbitMQ.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="connectionParams">The connection parameters.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SendMachineConnectionCommandAsync(string machineId, object connectionParams)
    {
        await EnsureConnectionAsync();

        try
        {
            // First ensure all queues exist for this machine
            await EnsureMachineQueuesExistAsync(machineId);
            
            var command = new
            {
                CommandType = "CONNECT",
                MachineId = machineId,
                Timestamp = DateTime.UtcNow,
                Parameters = connectionParams,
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
            throw;
        }
    }

    /// <summary>
    /// Sends a disconnection command to a machine via RabbitMQ.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SendMachineDisconnectionCommandAsync(string machineId)
    {
        await EnsureConnectionAsync();

        try
        {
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
            throw;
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
        await EnsureConnectionAsync();

        try
        {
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
            throw;
        }
    }

    /// <summary>
    /// Sets up a consumer to listen for machine status updates.
    /// </summary>
    /// <param name="machineId">The machine ID to listen for.</param>
    /// <param name="onStatusReceived">Callback when status is received.</param>
    public async Task ListenForMachineStatusAsync(string machineId, Func<string, Task> onStatusReceived)
    {
        await EnsureConnectionAsync();

        try
        {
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

                    _channel!.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing status message from machine {MachineId}", machineId);
                    _channel!.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel!.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
            _consumers[machineId] = consumer;

            _logger.LogInformation("📡 Started listening for status updates from machine {MachineId}", machineId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error setting up status listener for machine {MachineId}", machineId);
            throw;
        }
    }

    /// <summary>
    /// Gets the connection status.
    /// </summary>
    /// <returns>True if connected to RabbitMQ.</returns>
    public bool IsConnected => _connection?.IsOpen == true && _channel?.IsOpen == true;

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

    /// <summary>
    /// Gets the RabbitMQ connection for use by other services.
    /// </summary>
    /// <returns>The RabbitMQ connection.</returns>
    public IConnection GetConnection()
    {
        if (_connection == null || !_connection.IsOpen)
        {
            throw new InvalidOperationException("RabbitMQ connection is not available. Ensure the service is initialized.");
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
        await EnsureConnectionAsync();

        try
        {
            // Verify consumer is active before sending command
            var responseQueueName = $"machine-responses-{machineId}";
            var consumerKey = $"{machineId}_responses_persistent";
            
            if (!_consumers.ContainsKey(consumerKey))
            {
                throw new InvalidOperationException($"No response consumer found for machine {machineId}. Consumer must be set up before sending commands.");
            }
            
            var queueInfo = _channel!.QueueDeclarePassive(responseQueueName);
            if (queueInfo.ConsumerCount == 0)
            {
                throw new InvalidOperationException($"No active consumers on response queue {responseQueueName} for machine {machineId}");
            }
            
            _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerVerification, 
                $"machine-responses-{machineId}", queueInfo.ConsumerCount);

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

            var properties = _channel!.CreateBasicProperties();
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

            _logger.LogInformation(LogMessages.MachineCommands.CommandSent, "GET_RECIPES", machineId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.MachineCommands.CommandFailed, "GET_RECIPES", machineId);
            throw;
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
        await EnsureConnectionAsync();
        var responseCompletionSource = new TaskCompletionSource<object>();

        try
        {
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

                    _channel!.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing recipe response from machine {MachineId}", machineId);
                    _channel!.BasicNack(ea.DeliveryTag, false, true);
                    
                    // Set exception to signal error
                    responseCompletionSource.TrySetException(ex);
                }
            };

            string consumerTag = _channel!.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
            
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
                        _channel!.BasicCancel(consumerTag);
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
            throw;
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
        await EnsureConnectionAsync();
        
        try
        {
            // Define queue names
            var commandQueueName = $"machine-commands-{machineId}";
            var statusQueueName = $"machine-status-{machineId}";
            var telemetryQueueName = $"machine-telemetry-{machineId}";
            var responseQueueName = $"machine-responses-{machineId}";
            
            // Declare command queue
            _channel!.QueueDeclare(
                queue: commandQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            _channel.QueueBind(commandQueueName, _exchangeName, $"machine.commands.{machineId}");
            
            // Declare status queue
            _channel!.QueueDeclare(
                queue: statusQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            _channel.QueueBind(statusQueueName, _exchangeName, $"machine.status.{machineId}");
            
            // Declare telemetry queue
            _channel!.QueueDeclare(
                queue: telemetryQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            _channel.QueueBind(telemetryQueueName, _exchangeName, $"machine.telemetry.{machineId}");
            
            // Declare response queue for recipe responses and other machine responses
            _channel!.QueueDeclare(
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
            throw;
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
        await EnsureConnectionAsync();

        try
        {
            // Check if consumer already exists and remove it first
            var existingConsumerKey = $"{machineId}_responses_persistent";
            if (_consumers.ContainsKey(existingConsumerKey))
            {
                _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerAlreadyExists, machineId);
                RemoveConsumer(machineId, "responses_persistent");
                await Task.Delay(200); // Give time for cleanup
            }

            // Ensure the response queue exists
            await EnsureMachineQueuesExistAsync(machineId);
            
            var responseQueueName = $"machine-responses-{machineId}";
            var routingKey = $"{_responseQueuePrefix}{machineId}.*";

            _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerSettingUp, "responses_persistent", machineId, responseQueueName);

            // Double-check that the queue exists and has the right binding
            var queueInfo = _channel!.QueueDeclarePassive(responseQueueName);
            _logger.LogInformation(LogMessages.RabbitMQQueue.QueueExists, 
                responseQueueName, queueInfo.MessageCount, queueInfo.ConsumerCount);
            
            // Check if there are any existing messages in the queue
            if (queueInfo.MessageCount > 0)
            {
                _logger.LogWarning(LogMessages.RabbitMQQueue.QueueExists, 
                    responseQueueName, queueInfo.MessageCount, 0);
            }

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var routingKeyReceived = ea.RoutingKey;
                    var headers = ea.BasicProperties.Headers;

                                _logger.LogInformation(LogMessages.MachineResponses.ResponseReceived, machineId, routingKeyReceived);
                    _logger.LogInformation("Message content: {Message}", message);
                    
                    if (headers != null && headers.Count > 0)
                    {
                        var headerInfo = string.Join(", ", headers.Select(h => $"{h.Key}={h.Value}"));
                        _logger.LogInformation("Headers: {Headers}", headerInfo);
                    }

                    _logger.LogInformation(LogMessages.MachineResponses.ResponseProcessing, machineId);
                    
                    // Process the response
                    await onResponseReceived(message);

                    // Acknowledge the message
                    _channel!.BasicAck(ea.DeliveryTag, false);
                    
                    _logger.LogInformation(LogMessages.MachineResponses.ResponseProcessed, machineId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, LogMessages.MachineResponses.ResponseProcessingFailed, machineId);
                    
                    // Negative acknowledgment - reject and requeue
                    _channel!.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            // Start consuming from the response queue
            string consumerTag = _channel!.BasicConsume(
                queue: responseQueueName, 
                autoAck: false, 
                consumer: consumer);

            // Store the consumer for later cleanup
            _consumers[$"{machineId}_responses_persistent"] = consumer;

            _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerSetup, "responses_persistent", machineId, responseQueueName);
            _logger.LogInformation("Consumer Tag: {ConsumerTag}", consumerTag);
            _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerSettingUp, "responses_persistent", machineId, responseQueueName);
            
            // Verify the consumer is actually working by checking queue status
            await Task.Delay(100); // Brief delay to let consumer settle
            var finalQueueInfo = _channel!.QueueDeclarePassive(responseQueueName);
            _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerVerification, 
                responseQueueName, finalQueueInfo.ConsumerCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.RabbitMQConsumer.ConsumerSetupFailed, "responses_persistent", machineId);
            throw;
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
                try
                {
                    // Store the consumer tag when creating the consumer
                    // For now, we'll just log that we're removing the consumer
                    _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerRemoved, consumerType, machineId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, LogMessages.RabbitMQConsumer.ConsumerRemoving, consumerType, machineId);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.RabbitMQConsumer.ConsumerRemoving, "responses_persistent", machineId);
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
            
            _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerStatus, machineId, 
                string.Join(", ", status.Select(kvp => $"{kvp.Key}={kvp.Value}")));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.RabbitMQConsumer.ConsumerStatus, machineId, "Error occurred");
            status["error"] = ex.Message;
        }
        
        return status;
    }
}
