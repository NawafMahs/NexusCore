using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.Recipes.Commands.CreateRecipe;
using NexusCore.Application.Recipes.Responses;
using NexusCore.Core.SharedKernel;
using NexusCore.Dashboard.API.Extensions;
using NexusCore.Dashboard.API.Models;
using NexusCore.Query.Application.Recipes.Queries.GetRecipe;
using NexusCore.Query.Application.Recipes.Queries.GetRecipes;
using NexusCore.Query.QueriesModel.Recipe;
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;

namespace NexusCore.Dashboard.API.Controllers.Admin;

[Area(nameof(Admin))]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[ApiController]
public class RecipeController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("GetRecipes")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<PaginatedList<RecipeQueryModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false, [FromQuery] bool approvedOnly = false, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10) =>
        (await _mediator.Send(new GetRecipesQuery(ActiveOnly: activeOnly, ApprovedOnly: approvedOnly, PageNumber: pageNumber, PageSize: pageSize))).ToActionResult();

    [HttpGet("GetRecipeWithRelations/{id:guid}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<Domain.Recipes.Entities.Recipe>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetWithRelations([Required] Guid id) =>
        (await _mediator.Send(new GetRecipeQuery(id))).ToActionResult();

    [HttpPost("CreateRecipe")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<CreatedRecipeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody][Required] CreateRecipeCommand command) =>
        (await _mediator.Send(command)).ToActionResult();
}

