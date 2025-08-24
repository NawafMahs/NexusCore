using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.Machines.Queries;
using NexusCore.Dashboard.API.Extensions;
using NexusCore.Dashboard.API.Models;

namespace NexusCore.Dashboard.API.Controllers.Admin;

/// <summary>
/// Controller for comprehensive machine monitoring and control operations.
/// Provides real-time monitoring capabilities for heating systems, recipe execution, and machine control.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("Machine Monitoring")]
public class MachineMonitoringController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<MachineMonitoringController> _logger;

    public MachineMonitoringController(
        IMediator mediator,
        ILogger<MachineMonitoringController> logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves comprehensive heating system data from a specific machine.
    /// </summary>
    /// <param name="machineId">The ID of the machine to retrieve heating data from.</param>
    /// <param name="query">The heating data query parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Comprehensive heating system data including temperatures, element status, and alerts.</returns>
    [HttpGet("Heating/{machineId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<MachineHeatingDataResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMachineHeatingData(
        Guid machineId,
        [FromQuery] GetMachineHeatingDataQuery query,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving heating data for machine {MachineId} requested by {RequestedBy}",
            machineId, query.RequestedBy);

        // Set the machine ID from the route parameter
        query.MachineId = machineId;

        var result = await _mediator.Send(query, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Retrieves real-time heating status for multiple machines.
    /// </summary>
    /// <param name="branchId">Optional branch ID to filter machines.</param>
    /// <param name="requestedBy">User requesting the data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Real-time heating status for all requested machines.</returns>
    [HttpGet("Heating/RealTime")]
    [ProducesResponseType(typeof(ApiResponse<List<MachineHeatingDataResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetRealTimeHeatingData(
        [FromQuery] Guid? branchId = null,
        [FromQuery] string requestedBy = "System",
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving real-time heating data for branch {BranchId} requested by {RequestedBy}",
            branchId, requestedBy);

        // For now, return a placeholder response
        // In Phase 2, this will be implemented with proper multi-machine querying
        var response = new List<MachineHeatingDataResponse>();

        return Ok(ApiResponse<List<MachineHeatingDataResponse>>.Ok(response));
    }

    /// <summary>
    /// Retrieves heating system alerts for a specific machine.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    /// <param name="severity">Optional severity filter (Info, Warning, Error, Critical).</param>
    /// <param name="activeOnly">Whether to return only active alerts.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of heating system alerts.</returns>
    [HttpGet("Heating/{machineId:guid}/Alerts")]
    [ProducesResponseType(typeof(ApiResponse<List<HeatingAlert>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetHeatingAlerts(
        Guid machineId,
        [FromQuery] string? severity = null,
        [FromQuery] bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving heating alerts for machine {MachineId}, severity: {Severity}, activeOnly: {ActiveOnly}",
            machineId, severity, activeOnly);

        // Get heating data which includes alerts
        var query = new GetMachineHeatingDataQuery
        {
            MachineId = machineId,
            RequestedBy = "System",
            IncludeHistoricalData = false
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
        {
            return result.ToActionResult();
        }

        var alerts = result.Value.Alerts;

        // Apply filters
        if (!string.IsNullOrEmpty(severity))
        {
            alerts = alerts.Where(a => a.Severity.Equals(severity, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (activeOnly)
        {
            alerts = alerts.Where(a => a.IsActive).ToList();
        }

        return Ok(ApiResponse<List<HeatingAlert>>.Ok(alerts));
    }

    /// <summary>
    /// Retrieves temperature trend data for a specific machine over time.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    /// <param name="hours">Number of hours of historical data to retrieve (max 168).</param>
    /// <param name="interval">Data point interval in minutes (default: 60).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Temperature trend data for visualization.</returns>
    [HttpGet("Heating/{machineId:guid}/Trends")]
    [ProducesResponseType(typeof(ApiResponse<List<HistoricalHeatingData>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTemperatureTrends(
        Guid machineId,
        [FromQuery] int hours = 24,
        [FromQuery] int interval = 60,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving temperature trends for machine {MachineId}, hours: {Hours}, interval: {Interval}",
            machineId, hours, interval);

        if (hours <= 0 || hours > 168)
        {
            return BadRequest(ApiResponse.BadRequest("Hours must be between 1 and 168 (7 days)"));
        }

        if (interval <= 0 || interval > 1440)
        {
            return BadRequest(ApiResponse.BadRequest("Interval must be between 1 and 1440 minutes"));
        }

        var query = new GetMachineHeatingDataQuery
        {
            MachineId = machineId,
            RequestedBy = "System",
            IncludeHistoricalData = true,
            HistoricalDataHours = hours
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
        {
            return result.ToActionResult();
        }

        var trends = result.Value.HistoricalData;

        return Ok(ApiResponse<List<HistoricalHeatingData>>.Ok(trends));
    }

    /// <summary>
    /// Gets the current status of all heating elements for a specific machine.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Status of all heating elements.</returns>
    [HttpGet("Heating/{machineId:guid}/Elements")]
    [ProducesResponseType(typeof(ApiResponse<List<HeatingElementStatus>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetHeatingElements(
        Guid machineId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving heating elements status for machine {MachineId}", machineId);

        var query = new GetMachineHeatingDataQuery
        {
            MachineId = machineId,
            RequestedBy = "System",
            IncludeHistoricalData = false
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
        {
            return result.ToActionResult();
        }

        var elements = result.Value.HeatingElements;

        return Ok(ApiResponse<List<HeatingElementStatus>>.Ok(elements));
    }

    /// <summary>
    /// Gets temperature comparisons (target vs actual) for a specific machine.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Temperature comparisons for all zones.</returns>
    [HttpGet("Heating/{machineId:guid}/Comparisons")]
    [ProducesResponseType(typeof(ApiResponse<List<TemperatureComparison>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTemperatureComparisons(
        Guid machineId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving temperature comparisons for machine {MachineId}", machineId);

        var query = new GetMachineHeatingDataQuery
        {
            MachineId = machineId,
            RequestedBy = "System",
            IncludeHistoricalData = false
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
        {
            return result.ToActionResult();
        }

        var comparisons = result.Value.TemperatureComparisons;

        return Ok(ApiResponse<List<TemperatureComparison>>.Ok(comparisons));
    }
}
