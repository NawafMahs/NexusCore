using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.SharedKernel;
using NexusCore.Dashboard.API.Extensions;
using NexusCore.Dashboard.API.Models;
using NexusCore.Query.Application.MachineRecipe.Queries;
using NexusCore.Query.QueriesModel.MachineRecipe;
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;

namespace NexusCore.Dashboard.API.Controllers;

[ApiVersion("1.0")]
[Route("api/[controller]")]
[ApiController]
public class MachineRecipesController(IMediator mediator, IMachineConnectivityService connectivityService) : ControllerBase
{
    private readonly IMediator _mediator = mediator;
    private readonly IMachineConnectivityService _connectivityService = connectivityService;

    [HttpGet("GetMachineRecipes")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<PaginatedList<MachineRecipeQueryModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10) =>
        (await _mediator.Send(new GetMachineRecipesQuery { PageNumber = pageNumber, PageSize = pageSize, ActiveOnly = activeOnly })).ToActionResult();

    [HttpGet("GetConnectedMachineRecipes")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<PaginatedList<MachineRecipeQueryModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetConnectedMachineRecipes([FromQuery] bool activeOnly = false, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        // Get connected machines first
        var connectedMachinesResult = await _connectivityService.GetConnectedMachinesAsync();
        if (!connectedMachinesResult.IsSuccess)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, 
                ApiResponse.InternalServerError(string.Join(", ", connectedMachinesResult.Errors)));
        }

        var connectedMachineIds = connectedMachinesResult.Value.ToList();
        
        // If no machines are connected, return empty result
        if (!connectedMachineIds.Any())
        {
            var emptyResult = new PaginatedList<MachineRecipeQueryModel>(new List<MachineRecipeQueryModel>(), 0, pageNumber, pageSize);
            return Ok(ApiResponse<PaginatedList<MachineRecipeQueryModel>>.Ok(emptyResult, "No connected machines found."));
        }

        // Filter recipes by connected machines
        var query = new GetMachineRecipesQuery 
        { 
            PageNumber = pageNumber, 
            PageSize = pageSize, 
            ActiveOnly = activeOnly,
            MachineSerialNumbers = connectedMachineIds
        };
        
        return (await _mediator.Send(query)).ToActionResult();
    }

    [HttpGet("GetMachineRecipeWithRelations/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<MachineRecipeQueryModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetWithRelations([Required] Guid id) =>
        (await _mediator.Send(new GetMachineRecipeByIdQuery(id))).ToActionResult();

    [HttpGet("GetRecipesByMachine/{machineId}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<MachineRecipeQueryModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByMachine([Required] string machineId) =>
        (await _mediator.Send(new GetRecipesByMachineQuery(machineId))).ToActionResult();

    [HttpGet("GetMachinesByRecipe/{recipeId:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<MachineRecipeQueryModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByRecipe([Required] Guid recipeId) =>
        (await _mediator.Send(new GetMachinesByRecipeQuery(recipeId))).ToActionResult();
}




