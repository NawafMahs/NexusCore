using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using NexusCore.Application.MTI.Commands.ConnectMachine;
using NexusCore.Application.MTI.Commands.DisconnectMachine;
using NexusCore.Core.SharedKernel;
using NexusCore.Dashboard.API.Extensions;
using NexusCore.Dashboard.API.Models;

namespace NexusCore.Dashboard.API.Controllers;

[ApiVersion("1.0")]
[Route("api/[controller]")]
[ApiController]
public class MTIController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpPost("ConnectMachine")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Connect([FromBody][Required] ConnectMachineCommand command) =>
        (await _mediator.Send(command)).ToActionResult();

    [HttpPost("DisconnectMachine/{machineId}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Disconnect([Required] string machineId) =>
        (await _mediator.Send(new DisconnectMachineCommand(machineId))).ToActionResult();
}
