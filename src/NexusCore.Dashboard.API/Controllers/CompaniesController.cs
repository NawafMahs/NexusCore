using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.Companies.Commands;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.Application.Company.Queries;
using NexusCore.Query.QueriesModel.Company;
using System.Net;

namespace NexusCore.Dashboard.API.Controllers;

/// <summary>
/// API controller for company operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class CompaniesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CompaniesController> _logger;

    public CompaniesController(IMediator mediator, ILogger<CompaniesController> logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get all companies, optionally filtered by active status.
    /// </summary>
    /// <param name="activeOnly">Whether to return only active companies.</param>
    /// <param name="pageNumber">The page number for pagination.</param>
    /// <param name="pageSize">The page size for pagination.</param>
    /// <returns>List of companies.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<CompanyQueryModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetCompanies(
        [FromQuery] bool activeOnly = false,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        _logger.LogInformation("Getting companies. ActiveOnly: {ActiveOnly}, Page: {Page}, PageSize: {PageSize}", 
            activeOnly, pageNumber, pageSize);
        
        var query = new GetCompaniesQuery(activeOnly, pageNumber, pageSize);
        var result = await _mediator.Send<Result<PaginatedList<CompanyQueryModel>>>(query);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get a specific company by ID.
    /// </summary>
    /// <param name="id">The company ID.</param>
    /// <returns>The company with the specified ID.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CompanyQueryModel), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> GetCompany(Guid id)
    {
        _logger.LogInformation("Getting company with ID {CompanyId}", id);
        
        var query = new GetCompanyByIdQuery(id);
        var result = await _mediator.Send<Result<CompanyQueryModel>>(query);

        if (!result.IsSuccess)
        {
            return NotFound(result.Errors);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Create a new company.
    /// </summary>
    /// <param name="command">The command containing company creation data.</param>
    /// <returns>The created company ID.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), (int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyCommand command)
    {
        _logger.LogInformation("Creating new company with name {CompanyName}", command.Name);
        
        var result = await _mediator.Send<Result<Guid>>(command);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }

        // Return the ID of the newly created company
        return CreatedAtAction(nameof(GetCompany), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Update an existing company.
    /// </summary>
    /// <param name="id">The company ID.</param>
    /// <param name="command">The command containing updated company data.</param>
    /// <returns>No content on success.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] UpdateCompanyCommand command)
    {
        // Ensure the ID in the route matches the ID in the command
        if (id != command.Id)
        {
            return BadRequest("The company ID in the URL must match the ID in the request body.");
        }

        _logger.LogInformation("Updating company with ID {CompanyId}", id);
        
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
    /// Delete a company.
    /// </summary>
    /// <param name="id">The company ID.</param>
    /// <returns>No content on success.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> DeleteCompany(Guid id)
    {
        _logger.LogInformation("Deleting company with ID {CompanyId}", id);
        
        var command = new DeleteCompanyCommand(id);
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
