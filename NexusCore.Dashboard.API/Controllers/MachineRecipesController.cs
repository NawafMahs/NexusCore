using Microsoft.AspNetCore.Mvc;
using NexusCore.Dashboard.API.Models.Recipe;
using NexusCore.Infrastructure.Messaging.RabbitMQ;
using System.Text.Json;

namespace NexusCore.Dashboard.API.Controllers;

/// <summary>
/// Controller for managing recipes on machines.
/// </summary>
[ApiController]
[Route("api/machines/{machineId}/recipes")]
public class MachineRecipesController : ControllerBase
{
    private readonly RabbitMQMachineService _rabbitMQMachineService;
    private readonly ILogger<MachineRecipesController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineRecipesController"/> class.
    /// </summary>
    /// <param name="rabbitMQMachineService">The RabbitMQ machine service.</param>
    /// <param name="logger">The logger.</param>
    public MachineRecipesController(
        RabbitMQMachineService rabbitMQMachineService,
        ILogger<MachineRecipesController> logger)
    {
        _rabbitMQMachineService = rabbitMQMachineService ?? throw new ArgumentNullException(nameof(rabbitMQMachineService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets all recipes from a machine.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="timeoutMs">Optional timeout in milliseconds.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipes from the machine.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RecipeDto>>> GetMachineRecipes(
        string machineId,
        [FromQuery] int timeoutMs = 10000,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving recipes from machine {MachineId}", machineId);
            
            // Generate a unique correlation ID for this request
            string correlationId = Guid.NewGuid().ToString();
            
            // Set up a callback to process the recipe response
            List<RecipeDto> recipes = new();
            var recipeResponseHandler = new Func<string, Task>(async (message) =>
            {
                try
                {
                    // Parse the JSON response into recipe objects
                    var parsedRecipes = JsonSerializer.Deserialize<List<RecipeDto>>(message);
                    if (parsedRecipes != null)
                    {
                        recipes.AddRange(parsedRecipes);
                    }
                    
                    await Task.CompletedTask;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error parsing recipe response from machine {MachineId}", machineId);
                    throw;
                }
            });
            
            // Start listening for the response
            var responseTask = await _rabbitMQMachineService.ListenForRecipeResponsesAsync(
                machineId, 
                recipeResponseHandler,
                correlationId,
                timeoutMs);
            
            // Send the request to get recipes
            await _rabbitMQMachineService.GetRecipesFromMachineAsync(machineId, correlationId);
            
            try
            {
                // Wait for the response with a timeout
                using var cts = new CancellationTokenSource(timeoutMs);
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, cts.Token);
                
                await responseTask.Task.WaitAsync(linkedCts.Token);
                
                return Ok(recipes);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return StatusCode(StatusCodes.Status408RequestTimeout, 
                    new { Error = $"Timeout waiting for recipe response from machine {machineId}" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recipes from machine {MachineId}", machineId);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Error = $"An error occurred while retrieving recipes: {ex.Message}" });
        }
    }
}



