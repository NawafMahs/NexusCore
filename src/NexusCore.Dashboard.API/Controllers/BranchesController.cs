using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.Branches.Commands;
using NexusCore.Application.Branches.Responses;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.Application.Branch.Queries;
using NexusCore.Query.QueriesModel.Branch;
using System.Net;

namespace NexusCore.Dashboard.API.Controllers;

/// <summary>
/// API controller for branch operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class BranchesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<BranchesController> _logger;

    public BranchesController(IMediator mediator, ILogger<BranchesController> logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get all branches, optionally filtered by company ID and/or active status.
    /// </summary>
    /// <param name="companyId">Optional company ID to filter branches by.</param>
    /// <param name="activeOnly">Whether to return only active branches.</param>
    /// <param name="pageNumber">The page number for pagination.</param>
    /// <param name="pageSize">The page size for pagination.</param>
    /// <returns>List of branches.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<BranchQueryModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetBranches(
        [FromQuery] Guid? companyId = null, 
        [FromQuery] bool activeOnly = false,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        _logger.LogInformation("Getting branches. CompanyId: {CompanyId}, ActiveOnly: {ActiveOnly}, Page: {Page}, PageSize: {PageSize}", 
            companyId, activeOnly, pageNumber, pageSize);
        
        var query = new GetBranchesQuery(companyId, activeOnly, pageNumber, pageSize);
        var result = await _mediator.Send<Result<PaginatedList<BranchQueryModel>>>(query);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get a specific branch by ID.
    /// </summary>
    /// <param name="id">The branch ID.</param>
    /// <returns>The branch with the specified ID.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BranchQueryModel), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> GetBranch(Guid id)
    {
        _logger.LogInformation("Getting branch with ID {BranchId}", id);
        
        var query = new GetBranchByIdQuery(id);
        var result = await _mediator.Send<Result<BranchQueryModel>>(query);

        if (!result.IsSuccess)
        {
            return NotFound(result.Errors);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Create a new branch.
    /// </summary>
    /// <param name="command">The command containing branch creation data.</param>
    /// <returns>The created branch ID.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), (int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> CreateBranch([FromBody] CreateBranchCommand command)
    {
        _logger.LogInformation("Creating new branch for company {CompanyId}", command.CompanyId);
        
        var result = await _mediator.Send<Result<CreatedBranchResponse>>(command);
 
        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }

        // Return the ID of the newly created branch
        return CreatedAtAction(nameof(GetBranch), new { id = result.Value.Id }, result.Value.Id);
    }

    /// <summary>
    /// Update an existing branch.
    /// </summary>
    /// <param name="id">The branch ID.</param>
    /// <param name="command">The command containing updated branch data.</param>
    /// <returns>No content on success.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> UpdateBranch(Guid id, [FromBody] UpdateBranchCommand command)
    {
        // Ensure the ID in the route matches the ID in the command
        if (id != command.Id)
        {
            return BadRequest("The branch ID in the URL must match the ID in the request body.");
        }

        _logger.LogInformation("Updating branch with ID {BranchId}", id);
        
        var result = await _mediator.Send<Result<Guid>>(command);

        if (!result.IsSuccess)
        {
            if (result.Errors.Any(e => e.Contains("not found")))
            {
                return NotFound(result.Errors);
            }
            return BadRequest(result.Errors);
        }

        return NoContent();
    }

    /// <summary>
    /// Delete a branch.
    /// </summary>
    /// <param name="id">The branch ID.</param>
    /// <returns>No content on success.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> DeleteBranch(Guid id)
    {
        _logger.LogInformation("Deleting branch with ID {BranchId}", id);
        
        var command = new DeleteBranchCommand(id);
        var result = await _mediator.Send<Result<bool>>(command);

        if (!result.IsSuccess)
        {
            if (result.Errors.Any(e => e.Contains("not found")))
            {
                return NotFound(result.Errors);
            }
            return BadRequest(result.Errors);
        }

        return NoContent();
    }
}