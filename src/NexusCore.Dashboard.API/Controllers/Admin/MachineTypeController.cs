using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.MachineTypes.Commands.CreateMachineType;
using NexusCore.Application.MachineTypes.Commands.DeleteMachineType;
using NexusCore.Application.MachineTypes.Commands.UpdateMachineType;
using NexusCore.Application.MachineTypes.Responses;
using NexusCore.Core.SharedKernel;
using NexusCore.Dashboard.API.Extensions;
using NexusCore.Dashboard.API.Models;
using NexusCore.Query.Application.MachineType.Queries;
using NexusCore.Query.QueriesModel.MachineType;
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;

namespace NexusCore.Dashboard.API.Controllers.Admin;

[Area(nameof(Admin))]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[ApiController]
public class MachineTypeController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("GetMachineTypes")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<PaginatedList<MachineTypeQueryModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool activeOnly = false,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? manufacturer = null,
        [FromQuery] string? modelSeries = null) =>
        (await _mediator.Send(new GetMachineTypesQuery
        {
            ActiveOnly = activeOnly,
            PageNumber = pageNumber,
            PageSize = pageSize,
            SearchTerm = searchTerm,
            Manufacturer = manufacturer,
            ModelSeries = modelSeries
        })).ToActionResult();

    [HttpGet("GetMachineTypeWithRelations/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<MachineTypeQueryModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetWithRelations([Required] Guid id) =>
        (await _mediator.Send(new GetMachineTypeByIdQuery(id))).ToActionResult();

    [HttpPost("CreateMachineType")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<CreateMachineTypeResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] CreateMachineTypeCommand command) =>
        (await _mediator.Send(command)).ToActionResult();

    [HttpPut("UpdateMachineType")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromBody] UpdateMachineTypeCommand command) =>
        (await _mediator.Send(command)).ToActionResult();

    [HttpDelete("DeleteMachineType/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([Required] Guid id) =>
        (await _mediator.Send(new DeleteMachineTypeCommand(id))).ToActionResult();
}
