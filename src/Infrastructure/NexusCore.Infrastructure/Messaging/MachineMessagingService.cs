using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Infrastructure.Messaging.Models;

namespace NexusCore.Infrastructure.Messaging
{
    /// <summary>
    /// Service for handling machine communication via messaging.
    /// </summary>
    public class MachineMessagingService : IMachineMessagingService
    {
        private const string TELEMETRY_EXCHANGE = "machines.telemetry";
        private const string COMMAND_EXCHANGE = "machines.commands";
        private const string COMMAND_ACK_EXCHANGE = "machines.command-acks";
        
        private readonly IMessageService _messageService;
        private readonly ILogger<MachineMessagingService> _logger;
        private readonly Dictionary<string, Func<MachineCommandAckMessage, Task>> _commandCallbacks = new();

        /// <summary>
        /// Event raised when telemetry is received from a machine.
        /// </summary>
        public event EventHandler<MachineTelemetryMessage>? TelemetryReceived;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineMessagingService"/> class.
        /// </summary>
        /// <param name="messageService">The message service.</param>
        /// <param name="logger">The logger.</param>
        public MachineMessagingService(IMessageService messageService, ILogger<MachineMessagingService> logger)
        {
            _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Initializes the machine messaging service.
        /// </summary>
        public async Task InitializeAsync()
        {
            await _messageService.InitializeAsync();
            
            // Subscribe to telemetry from all machines
            await _messageService.SubscribeAsync<MachineTelemetryMessage>(
                TELEMETRY_EXCHANGE,
                HandleTelemetryMessage,
                "#");  // All routing keys
                
            // Subscribe to command acknowledgments
            await _messageService.SubscribeAsync<MachineCommandAckMessage>(
                COMMAND_ACK_EXCHANGE,
                HandleCommandAckMessage,
                "#");  // All routing keys
                
            _logger.LogInformation("Machine messaging service initialized");
        }

        /// <summary>
        /// Sends a command to a machine (interface implementation).
        /// </summary>
        /// <param name="machineId">The machine ID.</param>
        /// <param name="command">The command to send.</param>
        /// <param name="parameters">The command parameters.</param>
        /// <param name="initiatedBy">Who initiated the command.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task SendCommandAsync(string machineId, string command, Dictionary<string, object> parameters, string initiatedBy)
        {
            await SendCommandAsync(machineId, command, parameters, initiatedBy, null);
        }

        /// <summary>
        /// Sends a command to a machine.
        /// </summary>
        /// <param name="machineId">The machine ID.</param>
        /// <param name="commandType">The command type.</param>
        /// <param name="parameters">The command parameters.</param>
        /// <param name="initiatedBy">The user who initiated the command.</param>
        /// <param name="callback">Optional callback for when the command is acknowledged.</param>
        public async Task SendCommandAsync(
            string machineId,
            string commandType,
            Dictionary<string, object> parameters,
            string initiatedBy,
            Func<MachineCommandAckMessage, Task>? callback = null)
        {
            var command = new MachineCommandMessage
            {
                MachineId = machineId,
                CommandType = commandType,
                Parameters = parameters ?? new Dictionary<string, object>(),
                InitiatedBy = initiatedBy
            };
            
            // If there's a callback, register it
            if (callback != null)
            {
                _commandCallbacks[command.MessageId] = callback;
            }
            
            // Publish the command
            await _messageService.PublishAsync(
                COMMAND_EXCHANGE,
                command,
                $"{machineId}.{commandType}");  // Routing key: machineId.commandType
                
            _logger.LogInformation(
                "Command {CommandType} sent to machine {MachineId} by {InitiatedBy}", 
                commandType, machineId, initiatedBy);
        }

        /// <summary>
        /// Publishes telemetry data on behalf of a machine (for testing).
        /// </summary>
        /// <param name="machineId">The machine ID.</param>
        /// <param name="status">The machine status.</param>
        /// <param name="sensorReadings">The sensor readings.</param>
        /// <param name="errorCodes">Optional error codes.</param>
        public async Task PublishTelemetryAsync(
            string machineId,
            string status,
            Dictionary<string, decimal> sensorReadings,
            List<string>? errorCodes = null)
        {
            var telemetry = new MachineTelemetryMessage
            {
                MachineId = machineId,
                Status = status,
                SensorReadings = sensorReadings ?? new Dictionary<string, decimal>(),
                ErrorCodes = errorCodes ?? new List<string>()
            };
            
            // Publish the telemetry
            await _messageService.PublishAsync(
                TELEMETRY_EXCHANGE,
                telemetry,
                machineId);  // Routing key: machineId
                
            _logger.LogDebug(
                "Telemetry published for machine {MachineId} with status {Status}", 
                machineId, status);
        }

        /// <summary>
        /// Publishes a command acknowledgment (for testing).
        /// </summary>
        /// <param name="machineId">The machine ID.</param>
        /// <param name="commandMessageId">The original command message ID.</param>
        /// <param name="success">Whether the command was successful.</param>
        /// <param name="errorMessage">Optional error message.</param>
        public async Task PublishCommandAckAsync(
            string machineId,
            string commandMessageId,
            bool success,
            string? errorMessage = null)
        {
            var ack = new MachineCommandAckMessage
            {
                MachineId = machineId,
                CommandMessageId = commandMessageId,
                Success = success,
                ErrorMessage = errorMessage ?? string.Empty
            };
            
            // Publish the acknowledgment
            await _messageService.PublishAsync(
                COMMAND_ACK_EXCHANGE,
                ack,
                machineId);  // Routing key: machineId
                
            _logger.LogDebug(
                "Command acknowledgment published for machine {MachineId}, command {CommandId}, success: {Success}", 
                machineId, commandMessageId, success);
        }

        private Task HandleTelemetryMessage(MachineTelemetryMessage message)
        {
            _logger.LogDebug(
                "Telemetry received from machine {MachineId} with status {Status}", 
                message.MachineId, message.Status);
                
            // Raise the event
            TelemetryReceived?.Invoke(this, message);
            
            return Task.CompletedTask;
        }

        private async Task HandleCommandAckMessage(MachineCommandAckMessage message)
        {
            _logger.LogDebug(
                "Command acknowledgment received from machine {MachineId}, command {CommandId}, success: {Success}", 
                message.MachineId, message.CommandMessageId, message.Success);
                
            // Find and invoke the callback, if any
            if (_commandCallbacks.TryGetValue(message.CommandMessageId, out var callback))
            {
                try
                {
                    await callback(message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in command acknowledgment callback");
                }
                finally
                {
                    // Remove the callback
                    _commandCallbacks.Remove(message.CommandMessageId);
                }
            }
        }
    }
}