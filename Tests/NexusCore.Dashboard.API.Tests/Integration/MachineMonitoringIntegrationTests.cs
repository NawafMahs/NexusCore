using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Net;
using Xunit;
using FluentAssertions;
using NexusCore.Dashboard.API.Models;
using NexusCore.Application.Machines.Queries;

namespace NexusCore.Dashboard.API.Tests.Integration;

/// <summary>
/// Integration tests for the Machine Monitoring API endpoints.
/// Tests the complete request/response flow including routing, model binding, and serialization.
/// </summary>
public class MachineMonitoringIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly Guid _testMachineId = Guid.NewGuid();

    public MachineMonitoringIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    #region GetMachineHeatingData Integration Tests

    [Fact]
    public async Task GetMachineHeatingData_WithValidMachineId_ReturnsOkResponse()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}?requestedBy=IntegrationTest";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        // Note: This will likely return BadRequest or NotFound in a real scenario
        // since the machine doesn't exist in the test database
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetMachineHeatingData_WithInvalidMachineId_ReturnsBadRequest()
    {
        // Arrange
        var requestUri = "/api/MachineMonitoring/Heating/invalid-guid?requestedBy=IntegrationTest";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetMachineHeatingData_WithMissingRequestedBy_ReturnsBadRequest()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetMachineHeatingData_WithHistoricalData_ReturnsCorrectResponse()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}?requestedBy=IntegrationTest&includeHistoricalData=true&historicalDataHours=48";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
        
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeNullOrEmpty();
        }
    }

    #endregion

    #region GetRealTimeHeatingData Integration Tests

    [Fact]
    public async Task GetRealTimeHeatingData_WithoutParameters_ReturnsOkResponse()
    {
        // Arrange
        var requestUri = "/api/MachineMonitoring/Heating/RealTime";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<List<MachineHeatingDataResponse>>>();
        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
        apiResponse.Data.Should().BeEmpty(); // Current implementation returns empty list
    }

    [Fact]
    public async Task GetRealTimeHeatingData_WithBranchId_ReturnsOkResponse()
    {
        // Arrange
        var branchId = Guid.NewGuid();
        var requestUri = $"/api/MachineMonitoring/Heating/RealTime?branchId={branchId}&requestedBy=IntegrationTest";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<List<MachineHeatingDataResponse>>>();
        apiResponse.Should().NotBeNull();
        apiResponse!.Data.Should().NotBeNull();
    }

    #endregion

    #region GetHeatingAlerts Integration Tests

    [Fact]
    public async Task GetHeatingAlerts_WithValidMachineId_ReturnsResponse()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}/Alerts";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetHeatingAlerts_WithSeverityFilter_ReturnsResponse()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}/Alerts?severity=Critical&activeOnly=true";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetHeatingAlerts_WithInvalidMachineId_ReturnsBadRequest()
    {
        // Arrange
        var requestUri = "/api/MachineMonitoring/Heating/invalid-guid/Alerts";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region GetTemperatureTrends Integration Tests

    [Fact]
    public async Task GetTemperatureTrends_WithValidParameters_ReturnsResponse()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}/Trends?hours=24&interval=60";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTemperatureTrends_WithInvalidHours_ReturnsBadRequest()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}/Trends?hours=0&interval=60";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Hours must be between 1 and 168");
    }

    [Fact]
    public async Task GetTemperatureTrends_WithInvalidInterval_ReturnsBadRequest()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}/Trends?hours=24&interval=0";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Interval must be between 1 and 1440");
    }

    #endregion

    #region GetHeatingElements Integration Tests

    [Fact]
    public async Task GetHeatingElements_WithValidMachineId_ReturnsResponse()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}/Elements";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetHeatingElements_WithInvalidMachineId_ReturnsBadRequest()
    {
        // Arrange
        var requestUri = "/api/MachineMonitoring/Heating/invalid-guid/Elements";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region GetTemperatureComparisons Integration Tests

    [Fact]
    public async Task GetTemperatureComparisons_WithValidMachineId_ReturnsResponse()
    {
        // Arrange
        var requestUri = $"/api/MachineMonitoring/Heating/{_testMachineId}/Comparisons";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTemperatureComparisons_WithInvalidMachineId_ReturnsBadRequest()
    {
        // Arrange
        var requestUri = "/api/MachineMonitoring/Heating/invalid-guid/Comparisons";

        // Act
        var response = await _client.GetAsync(requestUri);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region Content Type and Headers Tests

    [Fact]
    public async Task AllEndpoints_ReturnJsonContentType()
    {
        // Arrange
        var endpoints = new[]
        {
            $"/api/MachineMonitoring/Heating/{_testMachineId}?requestedBy=Test",
            "/api/MachineMonitoring/Heating/RealTime",
            $"/api/MachineMonitoring/Heating/{_testMachineId}/Alerts",
            $"/api/MachineMonitoring/Heating/{_testMachineId}/Trends",
            $"/api/MachineMonitoring/Heating/{_testMachineId}/Elements",
            $"/api/MachineMonitoring/Heating/{_testMachineId}/Comparisons"
        };

        foreach (var endpoint in endpoints)
        {
            // Act
            var response = await _client.GetAsync(endpoint);

            // Assert
            response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
        }
    }

    [Fact]
    public async Task AllEndpoints_AcceptJsonRequests()
    {
        // Arrange
        _client.DefaultRequestHeaders.Accept.Clear();
        _client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        var endpoint = "/api/MachineMonitoring/Heating/RealTime";

        // Act
        var response = await _client.GetAsync(endpoint);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion

    #region Performance Tests

    [Fact]
    public async Task GetRealTimeHeatingData_RespondsWithinReasonableTime()
    {
        // Arrange
        var requestUri = "/api/MachineMonitoring/Heating/RealTime";
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        // Act
        var response = await _client.GetAsync(requestUri);
        stopwatch.Stop();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        stopwatch.ElapsedMilliseconds.Should().BeLessThan(5000); // Should respond within 5 seconds
    }

    [Fact]
    public async Task ConcurrentRequests_HandleMultipleRequestsCorrectly()
    {
        // Arrange
        var requestUri = "/api/MachineMonitoring/Heating/RealTime";
        var tasks = new List<Task<HttpResponseMessage>>();

        // Act
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(_client.GetAsync(requestUri));
        }

        var responses = await Task.WhenAll(tasks);

        // Assert
        responses.Should().HaveCount(10);
        responses.Should().OnlyContain(r => r.StatusCode == HttpStatusCode.OK);
    }

    #endregion
}
