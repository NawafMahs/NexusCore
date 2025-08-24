using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using NexusCore.Application.Branches.Commands;
using NexusCore.Application.Branches.Responses;
using NexusCore.Core.SharedKernel;
using NexusCore.Dashboard.API.Extensions;
using NexusCore.Dashboard.API.Models;
using NexusCore.Query.Application.Branch.Queries;
using NexusCore.Query.QueriesModel.Branch;

namespace NexusCore.Dashboard.API.Controllers.Admin;

[Area(nameof(Admin))]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[ApiController]
public class BranchController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("GetBranches")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<PaginatedList<BranchQueryModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? companyId = null, [FromQuery] bool activeOnly = false, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10) =>
        (await _mediator.Send(new GetBranchesQuery(companyId, activeOnly, pageNumber, pageSize))).ToActionResult();

    [HttpGet("GetBranchWithRelations/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<BranchQueryModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetWithRelations([Required] Guid id) =>
        (await _mediator.Send(new GetBranchByIdQuery(id))).ToActionResult();

    [HttpPost("CreateBranch")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<CreatedBranchResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody][Required] CreateBranchCommand command) =>
        (await _mediator.Send(command)).ToActionResult();

    [HttpPut]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromBody][Required] UpdateBranchCommand command) =>
        (await _mediator.Send(command)).ToActionResult();

    [HttpDelete("DeleteBranch/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([Required] Guid id) =>
        (await _mediator.Send(new DeleteBranchCommand(id))).ToActionResult();

    [HttpPatch("UpdatePartial/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdatePartial([Required] Guid id, [FromBody][Required] UpdateBranchPartialCommand command)
    {
        command.Id = id;
        return (await _mediator.Send(command)).ToActionResult();
    }

    [HttpPatch("UpdateContactInfo/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateContactInfo([Required] Guid id, [FromBody][Required] UpdateBranchContactInfoCommand command)
    {
        command.Id = id;
        return (await _mediator.Send(command)).ToActionResult();
    }

    [HttpPatch("UpdateName/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateName([Required] Guid id, [FromBody][Required] UpdateValueRequest request)
    {
        var command = new UpdateBranchNameCommand { Id = id, Value = request.Value };
        return (await _mediator.Send(command)).ToActionResult();
    }

    [HttpPatch("UpdateAddress/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateAddress([Required] Guid id, [FromBody][Required] UpdateValueRequest request)
    {
        var command = new UpdateBranchAddressCommand { Id = id, Value = request.Value };
        return (await _mediator.Send(command)).ToActionResult();
    }

    [HttpPatch("UpdatePhoneNumber/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdatePhoneNumber([Required] Guid id, [FromBody][Required] UpdateValueRequest request)
    {
        var command = new UpdateBranchPhoneNumberCommand { Id = id, Value = request.Value };
        return (await _mediator.Send(command)).ToActionResult();
    }

    [HttpPatch("UpdateEmail/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateEmail([Required] Guid id, [FromBody][Required] UpdateValueRequest request)
    {
        var command = new UpdateBranchEmailCommand { Id = id, Value = request.Value };
        return (await _mediator.Send(command)).ToActionResult();
    }

    [HttpPatch("UpdateStatus/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateStatus([Required] Guid id, [FromBody][Required] UpdateBoolValueRequest request)
    {
        var command = new UpdateBranchStatusCommand { Id = id, Value = request.Value };
        return (await _mediator.Send(command)).ToActionResult();
    }
}
