using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Messaging.RabbitMQ;
using NexusCore.Utilities;
using RecipeDtoApi = NexusCore.Dashboard.API.Models.Recipe.RecipeDto;

namespace NexusCore.Dashboard.API.Controllers;

/// <summary>
/// Controller for managing recipes on machines.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MachineRecipesController : ControllerBase
{
    private readonly RabbitMQMachineService _rabbitMQMachineService;
    private readonly MachineRecipeResponseHandler _recipeResponseHandler;
    private readonly ILogger<MachineRecipesController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineRecipesController"/> class.
    /// </summary>
    /// <param name="rabbitMQMachineService">The RabbitMQ machine service.</param>
    /// <param name="logger">The logger.</param>
    public MachineRecipesController(
        RabbitMQMachineService rabbitMQMachineService,
        MachineRecipeResponseHandler recipeResponseHandler,
        ILogger<MachineRecipesController> logger)
    {
        _rabbitMQMachineService = rabbitMQMachineService ?? throw new ArgumentNullException(nameof(rabbitMQMachineService));
        _recipeResponseHandler = recipeResponseHandler ?? throw new ArgumentNullException(nameof(recipeResponseHandler));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets all recipes from a machine.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="timeoutMs">Optional timeout in milliseconds.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipes from the machine.</returns>
    [HttpGet("machine/{machineId}")]
    public async Task<IActionResult> GetRecipesFromMachine(string machineId, [FromQuery] int timeoutMs = 10000)
    {
        try
        {
            _logger.LogInformation(LogMessages.RecipeManagement.RecipeRequested, machineId);

            // Generate a unique correlation ID for this request
            var correlationId = Guid.NewGuid().ToString();
            
            // Set up a callback to process the recipe response
            List<RecipeDtoApi> recipes = new();
            var recipeResponseHandler = new Func<string, Task>(async (message) =>
            {
                try
                {
                    _logger.LogInformation(LogMessages.RecipeManagement.RecipeReceived, machineId);
                    
                    // Use the MachineRecipeResponseHandler to process the response
                    var processedRecipes = _recipeResponseHandler.ProcessRecipeResponse(message);
                    
                    _logger.LogInformation(LogMessages.RecipeResponseHandling.ResponseProcessing, machineId);
                    
                    // Convert Infrastructure RecipeDto to Dashboard.API RecipeDto
                    var dashboardRecipes = processedRecipes.Select(r => new RecipeDtoApi
                    {
                        Id = Guid.NewGuid(), // Generate new GUID since we can't convert int to Guid
                        Name = r.Name,
                        TankTemperature = r.TankTemperature,
                        FountainTemperature = r.FountainTemperature,
                        HeatingGoal = r.HeatingGoal,
                        CoolingGoal = r.CoolingGoal,
                        CreatedAt = r.CreatedAt
                    }).ToList();
                    
                    recipes.AddRange(dashboardRecipes);
                    _logger.LogInformation(LogMessages.RecipeResponseHandling.ResponseConverted, dashboardRecipes.Count, machineId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, LogMessages.RecipeResponseHandling.ResponseProcessing, machineId);
                    throw; // Re-throw to propagate the error
                }
            });

            // Set up temporary response consumer for this specific request
            _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerSettingUp, "responses_persistent", machineId, $"machine-responses-{machineId}");
            await _rabbitMQMachineService.SetupResponseConsumerAsync(machineId, recipeResponseHandler);

            try
            {
                // Wait a moment for consumer to be fully established
                await Task.Delay(500);
                
                // Double-check consumer is ready
                _logger.LogInformation(LogMessages.General.ProcessingStarted, "Consumer verification", machineId);
                
                // Check consumer status before sending command
                var consumerStatus = _rabbitMQMachineService.GetConsumerStatus(machineId);
                _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerStatus, machineId, 
                    string.Join(", ", consumerStatus.Select(kvp => $"{kvp.Key}={kvp.Value}")));
                
                // Send the GET_RECIPES command to the machine
                _logger.LogInformation(LogMessages.MachineCommands.SendingCommand, "GET_RECIPES", machineId);
                await _rabbitMQMachineService.GetRecipesFromMachineAsync(machineId, correlationId);

                // Wait for response with proper timeout handling
                var startTime = DateTime.UtcNow;
                var responseReceived = false;

                // Wait for response with timeout
                while (!responseReceived && (DateTime.UtcNow - startTime).TotalMilliseconds < timeoutMs)
                {
                    if (recipes.Any())
                    {
                        responseReceived = true;
                        _logger.LogInformation(LogMessages.MachineResponses.ResponseReceived, machineId, (DateTime.UtcNow - startTime).TotalMilliseconds);
                        break;
                    }
                    
                    // Wait a bit before checking again
                    await Task.Delay(200);
                }

                if (responseReceived && recipes.Any())
                {
                    _logger.LogInformation(LogMessages.RecipeManagement.RecipeProcessed, recipes.Count, machineId);
                    return Ok(new
                    {
                        machineId = machineId,
                        recipes = recipes,
                        count = recipes.Count,
                        timestamp = DateTime.UtcNow,
                        correlationId = correlationId,
                        message = "Recipes retrieved successfully from machine",
                        responseTimeMs = (DateTime.UtcNow - startTime).TotalMilliseconds
                    });
                }
                else
                {
                    var elapsedMs = (DateTime.UtcNow - startTime).TotalMilliseconds;
                    _logger.LogWarning(LogMessages.RecipeManagement.RecipeTimeout, machineId);
                    
                    return StatusCode(408, new 
                    { 
                        error = $"Timeout waiting for recipe response from machine {machineId}",
                        machineId = machineId,
                        timeoutMs = timeoutMs,
                        elapsedMs = elapsedMs,
                        correlationId = correlationId,
                        message = "No response received within timeout period"
                    });
                }
            }
            finally
            {
                // Give a little extra time for any late responses before cleanup
                await Task.Delay(1000);
                
                // Clean up the temporary consumer after use
                _logger.LogInformation(LogMessages.RabbitMQConsumer.ConsumerRemoving, "responses_persistent", machineId);
                _rabbitMQMachineService.RemoveConsumer(machineId, "responses_persistent");
                
                // Wait a bit more to ensure cleanup is complete
                await Task.Delay(500);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.APIController.RequestFailed, machineId);
            return StatusCode(500, new 
            { 
                error = $"An error occurred while retrieving recipes: {ex.Message}",
                machineId = machineId
            });
        }
    }
}




