using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ;

/// <summary>
/// Represents the machine recipe response from Go clients.
/// This model matches the JSON structure provided by Go-based machine clients.
/// </summary>
public class MachineRecipeResponse
{
    /// <summary>
    /// Gets or sets the collection of recipes.
    /// </summary>
    [JsonPropertyName("recipes")]
    public List<MachineRecipeDto> Recipes { get; set; } = new List<MachineRecipeDto>();

    /// <summary>
    /// Gets or sets the total count of recipes.
    /// </summary>
    [JsonPropertyName("count")]
    public int Count { get; set; }

    /// <summary>
    /// Gets or sets the Arabic message.
    /// </summary>
    [JsonPropertyName("messageAr")]
    public string MessageAr { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the English message.
    /// </summary>
    [JsonPropertyName("messageEn")]
    public string MessageEn { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the data source information.
    /// </summary>
    [JsonPropertyName("dataSource")]
    public string DataSource { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the timestamp when the response was generated.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// Represents a machine recipe as returned by Go clients.
/// </summary>
public class MachineRecipeDto
{
    /// <summary>
    /// Gets or sets the recipe identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the recipe name.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the tank temperature.
    /// </summary>
    [JsonPropertyName("tankTemp")]
    public decimal TankTemp { get; set; }

    /// <summary>
    /// Gets or sets the fountain temperature.
    /// </summary>
    [JsonPropertyName("fountainTemp")]
    public decimal FountainTemp { get; set; }

    /// <summary>
    /// Gets or sets the heating goal temperature.
    /// </summary>
    [JsonPropertyName("heatingGoal")]
    public decimal HeatingGoal { get; set; }

    /// <summary>
    /// Gets or sets the cooling goal temperature.
    /// </summary>
    [JsonPropertyName("coolingGoal")]
    public decimal CoolingGoal { get; set; }

    /// <summary>
    /// Gets or sets the creation timestamp.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Converts this machine recipe to a standard RecipeDto format.
    /// </summary>
    /// <returns>A RecipeDto object.</returns>
    public RecipeDto ToRecipeDto()
    {
        return new RecipeDto
        {
            Id = this.Id,
            Name = this.Name,
            TankTemperature = this.TankTemp,
            FountainTemperature = this.FountainTemp,
            HeatingGoal = this.HeatingGoal,
            CoolingGoal = this.CoolingGoal,
            CreatedAt = this.CreatedAt
        };
    }
}

/// <summary>
/// Basic RecipeDto for internal use within the Infrastructure layer.
/// </summary>
public class RecipeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal TankTemperature { get; set; }
    public decimal FountainTemperature { get; set; }
    public decimal HeatingGoal { get; set; }
    public decimal CoolingGoal { get; set; }
    public DateTime CreatedAt { get; set; }
}
