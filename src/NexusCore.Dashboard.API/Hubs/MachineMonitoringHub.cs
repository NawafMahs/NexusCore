using Microsoft.AspNetCore.SignalR;
using NexusCore.Application.Machines.Queries;

namespace NexusCore.Dashboard.API.Hubs;

/// <summary>
/// SignalR hub for real-time machine monitoring and control communications.
/// Provides live updates for heating data, recipe execution, machine status, and alerts.
/// </summary>
public class MachineMonitoringHub : Hub
{
    private readonly ILogger<MachineMonitoringHub> _logger;

    public MachineMonitoringHub(ILogger<MachineMonitoringHub> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Called when a client connects to the hub.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var connectionId = Context.ConnectionId;
        var userIdentifier = Context.UserIdentifier ?? "Anonymous";
        
        _logger.LogInformation("Client {ConnectionId} connected to MachineMonitoringHub (User: {UserIdentifier})", 
            connectionId, userIdentifier);

        // Send welcome message with connection info
        await Clients.Caller.SendAsync("Connected", new
        {
            ConnectionId = connectionId,
            ConnectedAt = DateTime.UtcNow,
            Message = "Connected to Machine Monitoring Hub"
        });

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Called when a client disconnects from the hub.
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var connectionId = Context.ConnectionId;
        var userIdentifier = Context.UserIdentifier ?? "Anonymous";

        if (exception != null)
        {
            _logger.LogWarning(exception, "Client {ConnectionId} disconnected from MachineMonitoringHub with error (User: {UserIdentifier})", 
                connectionId, userIdentifier);
        }
        else
        {
            _logger.LogInformation("Client {ConnectionId} disconnected from MachineMonitoringHub (User: {UserIdentifier})", 
                connectionId, userIdentifier);
        }

        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Subscribes a client to receive real-time updates for a specific machine.
    /// </summary>
    /// <param name="machineId">The ID of the machine to monitor.</param>
    public async Task SubscribeToMachine(string machineId)
    {
        if (string.IsNullOrEmpty(machineId))
        {
            await Clients.Caller.SendAsync("Error", "Machine ID is required");
            return;
        }

        var groupName = $"Machine_{machineId}";
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

        _logger.LogInformation("Client {ConnectionId} subscribed to machine {MachineId}", 
            Context.ConnectionId, machineId);

        await Clients.Caller.SendAsync("SubscriptionConfirmed", new
        {
            MachineId = machineId,
            GroupName = groupName,
            SubscribedAt = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Unsubscribes a client from receiving updates for a specific machine.
    /// </summary>
    /// <param name="machineId">The ID of the machine to stop monitoring.</param>
    public async Task UnsubscribeFromMachine(string machineId)
    {
        if (string.IsNullOrEmpty(machineId))
        {
            await Clients.Caller.SendAsync("Error", "Machine ID is required");
            return;
        }

        var groupName = $"Machine_{machineId}";
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);

        _logger.LogInformation("Client {ConnectionId} unsubscribed from machine {MachineId}", 
            Context.ConnectionId, machineId);

        await Clients.Caller.SendAsync("UnsubscriptionConfirmed", new
        {
            MachineId = machineId,
            GroupName = groupName,
            UnsubscribedAt = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Subscribes a client to receive updates for all machines in a specific branch.
    /// </summary>
    /// <param name="branchId">The ID of the branch to monitor.</param>
    public async Task SubscribeToBranch(string branchId)
    {
        if (string.IsNullOrEmpty(branchId))
        {
            await Clients.Caller.SendAsync("Error", "Branch ID is required");
            return;
        }

        var groupName = $"Branch_{branchId}";
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

        _logger.LogInformation("Client {ConnectionId} subscribed to branch {BranchId}", 
            Context.ConnectionId, branchId);

        await Clients.Caller.SendAsync("BranchSubscriptionConfirmed", new
        {
            BranchId = branchId,
            GroupName = groupName,
            SubscribedAt = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Unsubscribes a client from receiving updates for a specific branch.
    /// </summary>
    /// <param name="branchId">The ID of the branch to stop monitoring.</param>
    public async Task UnsubscribeFromBranch(string branchId)
    {
        if (string.IsNullOrEmpty(branchId))
        {
            await Clients.Caller.SendAsync("Error", "Branch ID is required");
            return;
        }

        var groupName = $"Branch_{branchId}";
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);

        _logger.LogInformation("Client {ConnectionId} unsubscribed from branch {BranchId}", 
            Context.ConnectionId, branchId);

        await Clients.Caller.SendAsync("BranchUnsubscriptionConfirmed", new
        {
            BranchId = branchId,
            GroupName = groupName,
            UnsubscribedAt = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Subscribes a client to receive heating system alerts.
    /// </summary>
    /// <param name="severity">Optional severity filter (Info, Warning, Error, Critical).</param>
    public async Task SubscribeToHeatingAlerts(string? severity = null)
    {
        var groupName = string.IsNullOrEmpty(severity) ? "HeatingAlerts_All" : $"HeatingAlerts_{severity}";
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

        _logger.LogInformation("Client {ConnectionId} subscribed to heating alerts (Severity: {Severity})", 
            Context.ConnectionId, severity ?? "All");

        await Clients.Caller.SendAsync("AlertSubscriptionConfirmed", new
        {
            Severity = severity ?? "All",
            GroupName = groupName,
            SubscribedAt = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Requests current status for a specific machine.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    public async Task RequestMachineStatus(string machineId)
    {
        if (string.IsNullOrEmpty(machineId))
        {
            await Clients.Caller.SendAsync("Error", "Machine ID is required");
            return;
        }

        _logger.LogInformation("Client {ConnectionId} requested status for machine {MachineId}", 
            Context.ConnectionId, machineId);

        // In a real implementation, this would trigger a status query
        // For now, send an acknowledgment
        await Clients.Caller.SendAsync("StatusRequested", new
        {
            MachineId = machineId,
            RequestedAt = DateTime.UtcNow,
            Message = "Status request received and processing"
        });
    }

    /// <summary>
    /// Sends a ping to test connection.
    /// </summary>
    public async Task Ping()
    {
        await Clients.Caller.SendAsync("Pong", new
        {
            Timestamp = DateTime.UtcNow,
            ConnectionId = Context.ConnectionId
        });
    }
}

/// <summary>
/// Service for sending real-time updates through the MachineMonitoringHub.
/// </summary>
public interface IMachineMonitoringHubService
{
    Task SendHeatingDataUpdate(string machineId, MachineHeatingDataResponse heatingData);
    Task SendTemperatureAlert(string machineId, HeatingAlert alert);
    Task SendMachineStatusUpdate(string machineId, string status, object? additionalData = null);
    Task SendRecipeExecutionUpdate(string machineId, object recipeStatus);
    Task SendBroadcastAlert(string message, string severity = "Info");
}

/// <summary>
/// Implementation of the machine monitoring hub service.
/// </summary>
public class MachineMonitoringHubService : IMachineMonitoringHubService
{
    private readonly IHubContext<MachineMonitoringHub> _hubContext;
    private readonly ILogger<MachineMonitoringHubService> _logger;

    public MachineMonitoringHubService(
        IHubContext<MachineMonitoringHub> hubContext,
        ILogger<MachineMonitoringHubService> logger)
    {
        _hubContext = hubContext ?? throw new ArgumentNullException(nameof(hubContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task SendHeatingDataUpdate(string machineId, MachineHeatingDataResponse heatingData)
    {
        var groupName = $"Machine_{machineId}";
        
        await _hubContext.Clients.Group(groupName).SendAsync("HeatingDataUpdate", new
        {
            MachineId = machineId,
            Timestamp = DateTime.UtcNow,
            Data = heatingData
        });

        _logger.LogDebug("Sent heating data update for machine {MachineId} to group {GroupName}", 
            machineId, groupName);
    }

    public async Task SendTemperatureAlert(string machineId, HeatingAlert alert)
    {
        var machineGroup = $"Machine_{machineId}";
        var alertGroup = $"HeatingAlerts_{alert.Severity}";
        var allAlertsGroup = "HeatingAlerts_All";

        var alertData = new
        {
            MachineId = machineId,
            Timestamp = DateTime.UtcNow,
            Alert = alert
        };

        // Send to machine-specific subscribers
        await _hubContext.Clients.Group(machineGroup).SendAsync("TemperatureAlert", alertData);
        
        // Send to alert subscribers
        await _hubContext.Clients.Group(alertGroup).SendAsync("TemperatureAlert", alertData);
        await _hubContext.Clients.Group(allAlertsGroup).SendAsync("TemperatureAlert", alertData);

        _logger.LogInformation("Sent temperature alert for machine {MachineId}: {AlertType} - {Severity}", 
            machineId, alert.AlertType, alert.Severity);
    }

    public async Task SendMachineStatusUpdate(string machineId, string status, object? additionalData = null)
    {
        var groupName = $"Machine_{machineId}";
        
        await _hubContext.Clients.Group(groupName).SendAsync("MachineStatusUpdate", new
        {
            MachineId = machineId,
            Status = status,
            Timestamp = DateTime.UtcNow,
            AdditionalData = additionalData
        });

        _logger.LogDebug("Sent status update for machine {MachineId}: {Status}", machineId, status);
    }

    public async Task SendRecipeExecutionUpdate(string machineId, object recipeStatus)
    {
        var groupName = $"Machine_{machineId}";
        
        await _hubContext.Clients.Group(groupName).SendAsync("RecipeExecutionUpdate", new
        {
            MachineId = machineId,
            Timestamp = DateTime.UtcNow,
            RecipeStatus = recipeStatus
        });

        _logger.LogDebug("Sent recipe execution update for machine {MachineId}", machineId);
    }

    public async Task SendBroadcastAlert(string message, string severity = "Info")
    {
        await _hubContext.Clients.All.SendAsync("BroadcastAlert", new
        {
            Message = message,
            Severity = severity,
            Timestamp = DateTime.UtcNow
        });

        _logger.LogInformation("Sent broadcast alert: {Message} (Severity: {Severity})", message, severity);
    }
}
