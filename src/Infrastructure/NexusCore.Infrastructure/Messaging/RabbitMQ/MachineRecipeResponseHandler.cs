using System.Text.Json;
using Microsoft.Extensions.Logging;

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
            _logger.LogDebug("Processing machine recipe response: {Response}", responseJson);

            // First try to deserialize as the new Go client format
            try
            {
                var machineResponse = JsonSerializer.Deserialize<MachineRecipeResponse>(responseJson, JsonOptions);
                
                if (machineResponse != null && machineResponse.Recipes != null)
                {
                    _logger.LogInformation("Successfully processed machine recipe response with {Count} recipes using new format", 
                        machineResponse.Recipes.Count);
                    
                    _logger.LogDebug("Message (AR): {MessageAr}, Message (EN): {MessageEn}", 
                        machineResponse.MessageAr, machineResponse.MessageEn);
                    
                    // Convert each machine recipe to the standard RecipeDto format
                    return machineResponse.Recipes.Select(r => r.ToRecipeDto()).ToList();
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to deserialize as MachineRecipeResponse, trying alternative format");
            }

            // If that fails, try to deserialize as a simple recipe array (fallback format)
            try
            {
                var recipes = JsonSerializer.Deserialize<List<RecipeDto>>(responseJson, JsonOptions);
                
                if (recipes != null)
                {
                    _logger.LogInformation("Successfully processed machine recipe response with {Count} recipes using fallback format", 
                        recipes.Count);
                    return recipes;
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to deserialize as List<RecipeDto>");
            }

            // If both fail, throw an exception
            throw new InvalidOperationException("Unable to deserialize recipe response in any known format");
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Error processing machine recipe response");
            throw new InvalidOperationException($"Error processing machine recipe response: {ex.Message}", ex);
        }
    }
}
