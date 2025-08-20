using System.Text.Json;
using Microsoft.Extensions.Logging;
using NexusCore.Utilities;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ;

/// <summary>
/// Handles recipe responses from machines via RabbitMQ.
/// Adapts between the Go client response format and the C# application format.
/// </summary>
public class MachineRecipeResponseHandler
{
    private readonly ILogger<MachineRecipeResponseHandler> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineRecipeResponseHandler"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public MachineRecipeResponseHandler(ILogger<MachineRecipeResponseHandler> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Processes recipe response from a machine via RabbitMQ.
    /// </summary>
    /// <param name="responseJson">The response JSON.</param>
    /// <returns>A list of recipes.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the response cannot be processed.</exception>
    public IEnumerable<RecipeDto> ProcessRecipeResponse(string responseJson)
    {
        try
        {
            _logger.LogDebug(LogMessages.RecipeResponseHandling.ResponseProcessingStarted, responseJson);

            // First try to deserialize as the new Go client format
            try
            {
                var machineResponse = JsonSerializer.Deserialize<MachineRecipeResponse>(responseJson, JsonOptions);
                
                if (machineResponse != null && machineResponse.Recipes != null)
                {
                    _logger.LogInformation(LogMessages.RecipeResponseHandling.ResponseProcessedWithNewFormat, 
                        machineResponse.Recipes.Count);
                    
                    _logger.LogDebug(LogMessages.RecipeResponseHandling.ResponseMessageInfo, 
                        machineResponse.MessageAr, machineResponse.MessageEn);
                    
                    // Convert each machine recipe to the standard RecipeDto format
                    return machineResponse.Recipes.Select(r => r.ToRecipeDto()).ToList();
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, LogMessages.RecipeResponseHandling.ResponseDeserializationFailed);
            }

            // If that fails, try to deserialize as a simple recipe array (fallback format)
            try
            {
                var recipes = JsonSerializer.Deserialize<List<RecipeDto>>(responseJson, JsonOptions);
                
                if (recipes != null)
                {
                    _logger.LogInformation(LogMessages.RecipeResponseHandling.ResponseProcessedWithFallbackFormat, 
                        recipes.Count);
                    return recipes;
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, LogMessages.RecipeResponseHandling.ResponseFallbackDeserializationFailed);
            }

            // If both fail, throw an exception
            throw new InvalidOperationException("Unable to deserialize recipe response in any known format");
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, LogMessages.RecipeResponseHandling.ResponseProcessingError);
            throw new InvalidOperationException($"Error processing machine recipe response: {ex.Message}", ex);
        }
    }
}
