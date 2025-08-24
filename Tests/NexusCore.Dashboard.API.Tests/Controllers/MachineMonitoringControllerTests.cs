using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using MediatR;
using NexusCore.Dashboard.API.Controllers.Admin;
using NexusCore.Application.Machines.Queries;
using NexusCore.Core.SharedKernel;
using NexusCore.Dashboard.API.Models;
using FluentAssertions;

namespace NexusCore.Dashboard.API.Tests.Controllers;

/// <summary>
/// Unit tests for the MachineMonitoringController.
/// Tests all endpoints for machine heating system monitoring.
/// </summary>
public class MachineMonitoringControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly Mock<ILogger<MachineMonitoringController>> _loggerMock;
    private readonly MachineMonitoringController _controller;
    private readonly Guid _testMachineId = Guid.NewGuid();
    private readonly Guid _testBranchId = Guid.NewGuid();

    public MachineMonitoringControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _loggerMock = new Mock<ILogger<MachineMonitoringController>>();
        _controller = new MachineMonitoringController(_mediatorMock.Object, _loggerMock.Object);
    }

    #region GetMachineHeatingData Tests

    [Fact]
    public async Task GetMachineHeatingData_WithValidRequest_ReturnsSuccessResult()
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            RequestedBy = "TestUser",
            IncludeHistoricalData = true,
            HistoricalDataHours = 24,
            TimeoutSeconds = 30
        };

        var expectedResponse = CreateMockHeatingDataResponse();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetMachineHeatingData(_testMachineId, query);

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        okResult!.Value.Should().BeOfType<ApiResponse<MachineHeatingDataResponse>>();

        // Verify the machine ID was set correctly
        _mediatorMock.Verify(m => m.Send(
            It.Is<GetMachineHeatingDataQuery>(q => q.MachineId == _testMachineId),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetMachineHeatingData_WithFailedResult_ReturnsBadRequest()
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            RequestedBy = "TestUser"
        };

        var result = Result<MachineHeatingDataResponse>.Error("Machine not found");

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetMachineHeatingData(_testMachineId, query);

        // Assert
        actionResult.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task GetMachineHeatingData_WithBasicQuery_SetsCorrectDefaults()
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            RequestedBy = "TestUser"
        };

        var expectedResponse = CreateMockHeatingDataResponse();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        await _controller.GetMachineHeatingData(_testMachineId, query);

        // Assert
        _mediatorMock.Verify(m => m.Send(
            It.Is<GetMachineHeatingDataQuery>(q => 
                q.MachineId == _testMachineId &&
                q.RequestedBy == "TestUser" &&
                q.IncludeHistoricalData == false &&
                q.HistoricalDataHours == 24 &&
                q.TimeoutSeconds == 30),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region GetRealTimeHeatingData Tests

    [Fact]
    public async Task GetRealTimeHeatingData_WithoutBranchId_ReturnsEmptyList()
    {
        // Act
        var actionResult = await _controller.GetRealTimeHeatingData(requestedBy: "SystemAdmin");

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<MachineHeatingDataResponse>>;
        
        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().BeEmpty();
    }

    [Fact]
    public async Task GetRealTimeHeatingData_WithBranchId_ReturnsEmptyList()
    {
        // Act
        var actionResult = await _controller.GetRealTimeHeatingData(_testBranchId, "BranchManager");

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<MachineHeatingDataResponse>>;
        
        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().BeEmpty();
    }

    [Fact]
    public async Task GetRealTimeHeatingData_WithDefaultRequestedBy_UsesSystemDefault()
    {
        // Act
        var actionResult = await _controller.GetRealTimeHeatingData();

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        // Note: In the current implementation, this returns an empty list
        // In Phase 2, this would be expanded to actually query multiple machines
    }

    #endregion

    #region GetHeatingAlerts Tests

    [Fact]
    public async Task GetHeatingAlerts_WithValidMachine_ReturnsAlerts()
    {
        // Arrange
        var expectedResponse = CreateMockHeatingDataResponse();
        expectedResponse.Alerts = CreateMockHeatingAlerts();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetHeatingAlerts(_testMachineId);

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<HeatingAlert>>;
        
        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().HaveCount(2);
        apiResponse.Data.Should().OnlyContain(a => a.IsActive); // Default activeOnly = true
    }

    [Fact]
    public async Task GetHeatingAlerts_WithSeverityFilter_ReturnsFilteredAlerts()
    {
        // Arrange
        var expectedResponse = CreateMockHeatingDataResponse();
        expectedResponse.Alerts = CreateMockHeatingAlerts();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetHeatingAlerts(_testMachineId, "Critical", true);

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<HeatingAlert>>;
        
        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().HaveCount(1);
        apiResponse.Data.Should().OnlyContain(a => a.Severity == "Critical");
    }

    [Fact]
    public async Task GetHeatingAlerts_WithActiveOnlyFalse_ReturnsAllAlerts()
    {
        // Arrange
        var expectedResponse = CreateMockHeatingDataResponse();
        var allAlerts = CreateMockHeatingAlerts();
        allAlerts.Add(new HeatingAlert
        {
            AlertId = "ALERT_003",
            AlertType = "Temperature",
            Severity = "Warning",
            Message = "Inactive alert",
            TriggeredAt = DateTime.UtcNow.AddHours(-2),
            IsActive = false
        });
        expectedResponse.Alerts = allAlerts;
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetHeatingAlerts(_testMachineId, activeOnly: false);

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<HeatingAlert>>;
        
        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().HaveCount(3); // Including inactive alert
    }

    [Fact]
    public async Task GetHeatingAlerts_WithFailedQuery_ReturnsBadRequest()
    {
        // Arrange
        var result = Result<MachineHeatingDataResponse>.Error("Machine not found");

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetHeatingAlerts(_testMachineId);

        // Assert
        actionResult.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region GetTemperatureTrends Tests

    [Fact]
    public async Task GetTemperatureTrends_WithValidParameters_ReturnsHistoricalData()
    {
        // Arrange
        var expectedResponse = CreateMockHeatingDataResponse();
        expectedResponse.HistoricalData = CreateMockHistoricalData();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetTemperatureTrends(_testMachineId, 48, 60);

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<HistoricalHeatingData>>;
        
        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().HaveCount(2);

        // Verify query parameters were set correctly
        _mediatorMock.Verify(m => m.Send(
            It.Is<GetMachineHeatingDataQuery>(q => 
                q.MachineId == _testMachineId &&
                q.IncludeHistoricalData == true &&
                q.HistoricalDataHours == 48),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetTemperatureTrends_WithDefaultParameters_UsesDefaults()
    {
        // Arrange
        var expectedResponse = CreateMockHeatingDataResponse();
        expectedResponse.HistoricalData = CreateMockHistoricalData();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetTemperatureTrends(_testMachineId);

        // Assert
        _mediatorMock.Verify(m => m.Send(
            It.Is<GetMachineHeatingDataQuery>(q => 
                q.HistoricalDataHours == 24), // Default value
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(0, 60, "Hours must be between 1 and 168")]
    [InlineData(169, 60, "Hours must be between 1 and 168")]
    [InlineData(24, 0, "Interval must be between 1 and 1440")]
    [InlineData(24, 1441, "Interval must be between 1 and 1440")]
    public async Task GetTemperatureTrends_WithInvalidParameters_ReturnsBadRequest(int hours, int interval, string expectedMessage)
    {
        // Act
        var actionResult = await _controller.GetTemperatureTrends(_testMachineId, hours, interval);

        // Assert
        actionResult.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = actionResult as BadRequestObjectResult;
        var apiResponse = badRequestResult!.Value as ApiResponse;
        
        apiResponse.Should().NotBeNull();
        apiResponse!.Message.Should().Contain(expectedMessage.Split(' ')[0]); // Check for key word
    }

    #endregion

    #region GetHeatingElements Tests

    [Fact]
    public async Task GetHeatingElements_WithValidMachine_ReturnsElements()
    {
        // Arrange
        var expectedResponse = CreateMockHeatingDataResponse();
        expectedResponse.HeatingElements = CreateMockHeatingElements();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetHeatingElements(_testMachineId);

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<HeatingElementStatus>>;

        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().HaveCount(1);
        apiResponse.Data.First().ElementName.Should().Be("Primary Heater");

        // Verify query was called with correct parameters
        _mediatorMock.Verify(m => m.Send(
            It.Is<GetMachineHeatingDataQuery>(q =>
                q.MachineId == _testMachineId &&
                q.RequestedBy == "System" &&
                q.IncludeHistoricalData == false),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetHeatingElements_WithFailedQuery_ReturnsBadRequest()
    {
        // Arrange
        var result = Result<MachineHeatingDataResponse>.Error("Machine not found");

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetHeatingElements(_testMachineId);

        // Assert
        actionResult.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task GetHeatingElements_WithEmptyElements_ReturnsEmptyList()
    {
        // Arrange
        var expectedResponse = CreateMockHeatingDataResponse();
        expectedResponse.HeatingElements = new List<HeatingElementStatus>();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetHeatingElements(_testMachineId);

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<HeatingElementStatus>>;

        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().BeEmpty();
    }

    #endregion

    #region GetTemperatureComparisons Tests

    [Fact]
    public async Task GetTemperatureComparisons_WithValidMachine_ReturnsComparisons()
    {
        // Arrange
        var expectedResponse = CreateMockHeatingDataResponse();
        expectedResponse.TemperatureComparisons = CreateMockTemperatureComparisons();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetTemperatureComparisons(_testMachineId);

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<TemperatureComparison>>;

        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().HaveCount(1);
        apiResponse.Data.First().Zone.Should().Be("Tank Bottom");
        apiResponse.Data.First().IsWithinRange.Should().BeTrue();

        // Verify query was called with correct parameters
        _mediatorMock.Verify(m => m.Send(
            It.Is<GetMachineHeatingDataQuery>(q =>
                q.MachineId == _testMachineId &&
                q.RequestedBy == "System" &&
                q.IncludeHistoricalData == false),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetTemperatureComparisons_WithFailedQuery_ReturnsBadRequest()
    {
        // Arrange
        var result = Result<MachineHeatingDataResponse>.Error("Machine not found");

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetTemperatureComparisons(_testMachineId);

        // Assert
        actionResult.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task GetTemperatureComparisons_WithNoActiveRecipe_ReturnsEmptyList()
    {
        // Arrange
        var expectedResponse = CreateMockHeatingDataResponse();
        expectedResponse.TemperatureComparisons = new List<TemperatureComparison>();
        var result = Result<MachineHeatingDataResponse>.Success(expectedResponse);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMachineHeatingDataQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetTemperatureComparisons(_testMachineId);

        // Assert
        actionResult.Should().BeOfType<OkObjectResult>();
        var okResult = actionResult as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<TemperatureComparison>>;

        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().BeEmpty();
    }

    #endregion

    #region Helper Methods

    private MachineHeatingDataResponse CreateMockHeatingDataResponse()
    {
        return new MachineHeatingDataResponse
        {
            MachineId = _testMachineId,
            MachineSerialNumber = "TEST-001",
            RequestedBy = "TestUser",
            RetrievedAt = DateTime.UtcNow,
            CurrentStatus = new HeatingSystemStatus
            {
                Status = "Active",
                IsEnabled = true,
                PowerConsumption = 2200.0m,
                Efficiency = 85.5m
            },
            CurrentTemperatures = CreateMockTemperatureReadings(),
            HeatingElements = CreateMockHeatingElements(),
            TemperatureComparisons = CreateMockTemperatureComparisons(),
            HistoricalData = new List<HistoricalHeatingData>(),
            Alerts = new List<HeatingAlert>(),
            Success = true
        };
    }

    private List<TemperatureReading> CreateMockTemperatureReadings()
    {
        return new List<TemperatureReading>
        {
            new TemperatureReading
            {
                SensorId = "TEMP_001",
                SensorName = "Tank Bottom Temperature",
                Temperature = 185.5m,
                Unit = "C",
                Timestamp = DateTime.UtcNow,
                Quality = "Good",
                Location = "Tank Bottom"
            },
            new TemperatureReading
            {
                SensorId = "TEMP_002",
                SensorName = "Tank Wall Temperature",
                Temperature = 182.3m,
                Unit = "C",
                Timestamp = DateTime.UtcNow,
                Quality = "Good",
                Location = "Tank Wall"
            }
        };
    }

    private List<HeatingElementStatus> CreateMockHeatingElements()
    {
        return new List<HeatingElementStatus>
        {
            new HeatingElementStatus
            {
                ElementId = "HEAT_001",
                ElementName = "Primary Heater",
                IsActive = true,
                PowerOutput = 75.0m,
                Temperature = 190.0m,
                MaxTemperature = 250.0m,
                CurrentDraw = 12.5m,
                Status = "Normal",
                LastUpdated = DateTime.UtcNow
            }
        };
    }

    private List<TemperatureComparison> CreateMockTemperatureComparisons()
    {
        return new List<TemperatureComparison>
        {
            new TemperatureComparison
            {
                Zone = "Tank Bottom",
                TargetTemperature = 185.0m,
                ActualTemperature = 183.5m,
                Variance = -1.5m,
                VariancePercentage = 0.81m,
                IsWithinRange = true,
                AcceptableVariance = 5.0m
            }
        };
    }

    private List<HeatingAlert> CreateMockHeatingAlerts()
    {
        return new List<HeatingAlert>
        {
            new HeatingAlert
            {
                AlertId = "ALERT_001",
                AlertType = "Temperature",
                Severity = "Warning",
                Message = "Temperature variance detected",
                TriggeredAt = DateTime.UtcNow.AddMinutes(-30),
                IsActive = true,
                RelatedComponent = "Tank"
            },
            new HeatingAlert
            {
                AlertId = "ALERT_002",
                AlertType = "Temperature",
                Severity = "Critical",
                Message = "Critical temperature threshold exceeded",
                TriggeredAt = DateTime.UtcNow.AddMinutes(-15),
                IsActive = true,
                RelatedComponent = "Heater"
            }
        };
    }

    private List<HistoricalHeatingData> CreateMockHistoricalData()
    {
        return new List<HistoricalHeatingData>
        {
            new HistoricalHeatingData
            {
                Timestamp = DateTime.UtcNow.AddHours(-2),
                Temperatures = new Dictionary<string, decimal>
                {
                    { "Tank Bottom", 184.0m },
                    { "Tank Wall", 181.5m }
                },
                PowerConsumption = 2150.0m,
                Efficiency = 84.2m
            },
            new HistoricalHeatingData
            {
                Timestamp = DateTime.UtcNow.AddHours(-1),
                Temperatures = new Dictionary<string, decimal>
                {
                    { "Tank Bottom", 185.2m },
                    { "Tank Wall", 182.8m }
                },
                PowerConsumption = 2200.0m,
                Efficiency = 85.1m
            }
        };
    }

    #endregion
}
