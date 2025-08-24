using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FluentAssertions;
using NexusCore.Dashboard.API.Hubs;
using NexusCore.Application.Machines.Queries;

namespace NexusCore.Dashboard.API.Tests.Hubs;

/// <summary>
/// Unit tests for the MachineMonitoringHub.
/// Tests SignalR hub functionality for real-time machine monitoring.
/// </summary>
public class MachineMonitoringHubTests
{
    private readonly Mock<ILogger<MachineMonitoringHub>> _loggerMock;
    private readonly Mock<HubCallerContext> _contextMock;
    private readonly Mock<IHubCallerClients> _clientsMock;
    private readonly Mock<IGroupManager> _groupsMock;
    private readonly Mock<IClientProxy> _clientProxyMock;
    private readonly MachineMonitoringHub _hub;
    private readonly string _connectionId = "test-connection-id";
    private readonly string _userIdentifier = "test-user";

    public MachineMonitoringHubTests()
    {
        _loggerMock = new Mock<ILogger<MachineMonitoringHub>>();
        _contextMock = new Mock<HubCallerContext>();
        _clientsMock = new Mock<IHubCallerClients>();
        _groupsMock = new Mock<IGroupManager>();
        _clientProxyMock = new Mock<IClientProxy>();

        _hub = new MachineMonitoringHub(_loggerMock.Object);

        // Setup context
        _contextMock.Setup(c => c.ConnectionId).Returns(_connectionId);
        _contextMock.Setup(c => c.UserIdentifier).Returns(_userIdentifier);
        _hub.Context = _contextMock.Object;

        // Setup clients
        _clientsMock.Setup(c => c.Caller).Returns(_clientProxyMock.Object);
        _hub.Clients = _clientsMock.Object;

        // Setup groups
        _hub.Groups = _groupsMock.Object;
    }

    #region Connection Tests

    [Fact]
    public async Task OnConnectedAsync_ShouldSendWelcomeMessage()
    {
        // Act
        await _hub.OnConnectedAsync();

        // Assert
        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "Connected",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0] != null),
                default),
            Times.Once);
    }

    [Fact]
    public async Task OnConnectedAsync_ShouldLogConnection()
    {
        // Act
        await _hub.OnConnectedAsync();

        // Assert
        _loggerMock.Verify(
            l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("connected to MachineMonitoringHub")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task OnDisconnectedAsync_WithoutException_ShouldLogNormalDisconnection()
    {
        // Act
        await _hub.OnDisconnectedAsync(null);

        // Assert
        _loggerMock.Verify(
            l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("disconnected from MachineMonitoringHub")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task OnDisconnectedAsync_WithException_ShouldLogWarning()
    {
        // Arrange
        var exception = new Exception("Connection lost");

        // Act
        await _hub.OnDisconnectedAsync(exception);

        // Assert
        _loggerMock.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("disconnected from MachineMonitoringHub with error")),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion

    #region Machine Subscription Tests

    [Fact]
    public async Task SubscribeToMachine_WithValidMachineId_ShouldAddToGroup()
    {
        // Arrange
        var machineId = Guid.NewGuid().ToString();
        var expectedGroupName = $"Machine_{machineId}";

        // Act
        await _hub.SubscribeToMachine(machineId);

        // Assert
        _groupsMock.Verify(
            g => g.AddToGroupAsync(_connectionId, expectedGroupName, default),
            Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "SubscriptionConfirmed",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0] != null),
                default),
            Times.Once);
    }

    [Fact]
    public async Task SubscribeToMachine_WithEmptyMachineId_ShouldSendError()
    {
        // Act
        await _hub.SubscribeToMachine("");

        // Assert
        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "Error",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0].ToString() == "Machine ID is required"),
                default),
            Times.Once);

        _groupsMock.Verify(
            g => g.AddToGroupAsync(It.IsAny<string>(), It.IsAny<string>(), default),
            Times.Never);
    }

    [Fact]
    public async Task SubscribeToMachine_WithNullMachineId_ShouldSendError()
    {
        // Act
        await _hub.SubscribeToMachine(null!);

        // Assert
        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "Error",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0].ToString() == "Machine ID is required"),
                default),
            Times.Once);
    }

    [Fact]
    public async Task UnsubscribeFromMachine_WithValidMachineId_ShouldRemoveFromGroup()
    {
        // Arrange
        var machineId = Guid.NewGuid().ToString();
        var expectedGroupName = $"Machine_{machineId}";

        // Act
        await _hub.UnsubscribeFromMachine(machineId);

        // Assert
        _groupsMock.Verify(
            g => g.RemoveFromGroupAsync(_connectionId, expectedGroupName, default),
            Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "UnsubscriptionConfirmed",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0] != null),
                default),
            Times.Once);
    }

    #endregion

    #region Branch Subscription Tests

    [Fact]
    public async Task SubscribeToBranch_WithValidBranchId_ShouldAddToGroup()
    {
        // Arrange
        var branchId = Guid.NewGuid().ToString();
        var expectedGroupName = $"Branch_{branchId}";

        // Act
        await _hub.SubscribeToBranch(branchId);

        // Assert
        _groupsMock.Verify(
            g => g.AddToGroupAsync(_connectionId, expectedGroupName, default),
            Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "BranchSubscriptionConfirmed",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0] != null),
                default),
            Times.Once);
    }

    [Fact]
    public async Task SubscribeToBranch_WithEmptyBranchId_ShouldSendError()
    {
        // Act
        await _hub.SubscribeToBranch("");

        // Assert
        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "Error",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0].ToString() == "Branch ID is required"),
                default),
            Times.Once);
    }

    [Fact]
    public async Task UnsubscribeFromBranch_WithValidBranchId_ShouldRemoveFromGroup()
    {
        // Arrange
        var branchId = Guid.NewGuid().ToString();
        var expectedGroupName = $"Branch_{branchId}";

        // Act
        await _hub.UnsubscribeFromBranch(branchId);

        // Assert
        _groupsMock.Verify(
            g => g.RemoveFromGroupAsync(_connectionId, expectedGroupName, default),
            Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "BranchUnsubscriptionConfirmed",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0] != null),
                default),
            Times.Once);
    }

    #endregion

    #region Alert Subscription Tests

    [Fact]
    public async Task SubscribeToHeatingAlerts_WithoutSeverity_ShouldSubscribeToAllAlerts()
    {
        // Act
        await _hub.SubscribeToHeatingAlerts();

        // Assert
        _groupsMock.Verify(
            g => g.AddToGroupAsync(_connectionId, "HeatingAlerts_All", default),
            Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "AlertSubscriptionConfirmed",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0] != null),
                default),
            Times.Once);
    }

    [Fact]
    public async Task SubscribeToHeatingAlerts_WithSeverity_ShouldSubscribeToSpecificSeverity()
    {
        // Arrange
        var severity = "Critical";

        // Act
        await _hub.SubscribeToHeatingAlerts(severity);

        // Assert
        _groupsMock.Verify(
            g => g.AddToGroupAsync(_connectionId, $"HeatingAlerts_{severity}", default),
            Times.Once);
    }

    #endregion

    #region Utility Method Tests

    [Fact]
    public async Task RequestMachineStatus_WithValidMachineId_ShouldSendAcknowledgment()
    {
        // Arrange
        var machineId = Guid.NewGuid().ToString();

        // Act
        await _hub.RequestMachineStatus(machineId);

        // Assert
        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "StatusRequested",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0] != null),
                default),
            Times.Once);
    }

    [Fact]
    public async Task RequestMachineStatus_WithEmptyMachineId_ShouldSendError()
    {
        // Act
        await _hub.RequestMachineStatus("");

        // Assert
        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "Error",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0].ToString() == "Machine ID is required"),
                default),
            Times.Once);
    }

    [Fact]
    public async Task Ping_ShouldSendPongResponse()
    {
        // Act
        await _hub.Ping();

        // Assert
        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "Pong",
                It.Is<object[]>(args => 
                    args.Length == 1 && 
                    args[0] != null),
                default),
            Times.Once);
    }

    #endregion
}

/// <summary>
/// Unit tests for the MachineMonitoringHubService.
/// Tests the service that sends real-time updates through the SignalR hub.
/// </summary>
public class MachineMonitoringHubServiceTests
{
    private readonly Mock<IHubContext<MachineMonitoringHub>> _hubContextMock;
    private readonly Mock<ILogger<MachineMonitoringHubService>> _loggerMock;
    private readonly Mock<IHubCallerClients> _clientsMock;
    private readonly Mock<IClientProxy> _clientProxyMock;
    private readonly MachineMonitoringHubService _service;
    private readonly string _testMachineId = Guid.NewGuid().ToString();

    public MachineMonitoringHubServiceTests()
    {
        _hubContextMock = new Mock<IHubContext<MachineMonitoringHub>>();
        _loggerMock = new Mock<ILogger<MachineMonitoringHubService>>();
        _clientsMock = new Mock<IHubCallerClients>();
        _clientProxyMock = new Mock<IClientProxy>();

        _hubContextMock.Setup(h => h.Clients).Returns(_clientsMock.Object);
        _clientsMock.Setup(c => c.Group(It.IsAny<string>())).Returns(_clientProxyMock.Object);
        _clientsMock.Setup(c => c.All).Returns(_clientProxyMock.Object);

        _service = new MachineMonitoringHubService(_hubContextMock.Object, _loggerMock.Object);
    }

    #region SendHeatingDataUpdate Tests

    [Fact]
    public async Task SendHeatingDataUpdate_WithValidData_ShouldSendToMachineGroup()
    {
        // Arrange
        var heatingData = new MachineHeatingDataResponse
        {
            MachineId = Guid.Parse(_testMachineId),
            MachineSerialNumber = "TEST-001",
            Success = true
        };

        // Act
        await _service.SendHeatingDataUpdate(_testMachineId, heatingData);

        // Assert
        _clientsMock.Verify(
            c => c.Group($"Machine_{_testMachineId}"),
            Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "HeatingDataUpdate",
                It.Is<object[]>(args =>
                    args.Length == 1 &&
                    args[0] != null),
                default),
            Times.Once);
    }

    #endregion

    #region SendTemperatureAlert Tests

    [Fact]
    public async Task SendTemperatureAlert_WithValidAlert_ShouldSendToMultipleGroups()
    {
        // Arrange
        var alert = new HeatingAlert
        {
            AlertId = "ALERT_001",
            AlertType = "Temperature",
            Severity = "Critical",
            Message = "Temperature threshold exceeded",
            IsActive = true
        };

        // Act
        await _service.SendTemperatureAlert(_testMachineId, alert);

        // Assert
        _clientsMock.Verify(c => c.Group($"Machine_{_testMachineId}"), Times.Once);
        _clientsMock.Verify(c => c.Group($"HeatingAlerts_{alert.Severity}"), Times.Once);
        _clientsMock.Verify(c => c.Group("HeatingAlerts_All"), Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "TemperatureAlert",
                It.Is<object[]>(args =>
                    args.Length == 1 &&
                    args[0] != null),
                default),
            Times.Exactly(3)); // Should send to 3 groups
    }

    #endregion

    #region SendMachineStatusUpdate Tests

    [Fact]
    public async Task SendMachineStatusUpdate_WithValidStatus_ShouldSendToMachineGroup()
    {
        // Arrange
        var status = "Producing";
        var additionalData = new { Temperature = 185.5, Efficiency = 85.2 };

        // Act
        await _service.SendMachineStatusUpdate(_testMachineId, status, additionalData);

        // Assert
        _clientsMock.Verify(
            c => c.Group($"Machine_{_testMachineId}"),
            Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "MachineStatusUpdate",
                It.Is<object[]>(args =>
                    args.Length == 1 &&
                    args[0] != null),
                default),
            Times.Once);
    }

    #endregion

    #region SendRecipeExecutionUpdate Tests

    [Fact]
    public async Task SendRecipeExecutionUpdate_WithValidRecipeStatus_ShouldSendToMachineGroup()
    {
        // Arrange
        var recipeStatus = new
        {
            RecipeId = Guid.NewGuid(),
            Status = "Running",
            Progress = 45.5
        };

        // Act
        await _service.SendRecipeExecutionUpdate(_testMachineId, recipeStatus);

        // Assert
        _clientsMock.Verify(
            c => c.Group($"Machine_{_testMachineId}"),
            Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "RecipeExecutionUpdate",
                It.Is<object[]>(args =>
                    args.Length == 1 &&
                    args[0] != null),
                default),
            Times.Once);
    }

    #endregion

    #region SendBroadcastAlert Tests

    [Fact]
    public async Task SendBroadcastAlert_WithMessage_ShouldSendToAllClients()
    {
        // Arrange
        var message = "System maintenance scheduled";
        var severity = "Info";

        // Act
        await _service.SendBroadcastAlert(message, severity);

        // Assert
        _clientsMock.Verify(c => c.All, Times.Once);

        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "BroadcastAlert",
                It.Is<object[]>(args =>
                    args.Length == 1 &&
                    args[0] != null),
                default),
            Times.Once);
    }

    [Fact]
    public async Task SendBroadcastAlert_WithoutSeverity_ShouldUseDefaultSeverity()
    {
        // Arrange
        var message = "Test message";

        // Act
        await _service.SendBroadcastAlert(message);

        // Assert
        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "BroadcastAlert",
                It.Is<object[]>(args =>
                    args.Length == 1 &&
                    args[0] != null),
                default),
            Times.Once);
    }

    #endregion
}
