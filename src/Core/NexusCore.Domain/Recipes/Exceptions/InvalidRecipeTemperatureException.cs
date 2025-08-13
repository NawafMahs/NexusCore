using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.Exceptions;

/// <summary>
/// Exception thrown when recipe temperatures are invalid.
/// </summary>
public sealed class InvalidRecipeTemperatureException : DomainException
{
    /// <summary>
    /// The type of temperature that is invalid.
    /// </summary>
    public string TemperatureType { get; }

    /// <summary>
    /// The invalid temperature value.
    /// </summary>
    public decimal Value { get; }

    /// <summary>
    /// The minimum allowed value.
    /// </summary>
    public decimal? MinimumAllowed { get; }

    /// <summary>
    /// The maximum allowed value.
    /// </summary>
    public decimal? MaximumAllowed { get; }

    /// <summary>
    /// Related temperatures for validation context.
    /// </summary>
    public RecipeTemperatures? RelatedTemperatures { get; private set; }

    /// <summary>
    /// The validation rule that was violated.
    /// </summary>
    public string ValidationRule { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidRecipeTemperatureException"/> class.
    /// </summary>
    public InvalidRecipeTemperatureException(
        string temperatureType,
        decimal value,
        string validationRule,
        decimal? minimumAllowed = null,
        decimal? maximumAllowed = null)
        : base(
            GetMessage(temperatureType, value, validationRule, minimumAllowed, maximumAllowed),
            "RECIPE_INVALID_TEMPERATURE")
    {
        TemperatureType = temperatureType ?? throw new ArgumentNullException(nameof(temperatureType));
        Value = value;
        ValidationRule = validationRule ?? throw new ArgumentNullException(nameof(validationRule));
        MinimumAllowed = minimumAllowed;
        MaximumAllowed = maximumAllowed;
        
        WithDetail("TemperatureType", temperatureType)
            .WithDetail("Value", value)
            .WithDetail("ValidationRule", validationRule);
        
        if (minimumAllowed.HasValue && maximumAllowed.HasValue)
        {
            WithDetail("AllowedRange", $"{minimumAllowed.Value}°C - {maximumAllowed.Value}°C");
        }
    }

    /// <summary>
    /// Creates an exception for out-of-range temperature.
    /// </summary>
    public static InvalidRecipeTemperatureException OutOfRange(
        string temperatureType,
        decimal value,
        decimal min,
        decimal max)
    {
        return new InvalidRecipeTemperatureException(
            temperatureType,
            value,
            "Temperature is outside the allowed range",
            min,
            max);
    }

    /// <summary>
    /// Creates an exception for invalid temperature relationships.
    /// </summary>
    public static InvalidRecipeTemperatureException InvalidRelationship(
        decimal heatingTemp,
        decimal coolingTemp,
        decimal pouringTemp,
        string specificRule)
    {
        var exception = new InvalidRecipeTemperatureException(
            "Recipe temperatures",
            0, // Not specific to one temperature
            specificRule);
        
        exception.RelatedTemperatures = new RecipeTemperatures
        {
            HeatingTemp = heatingTemp,
            CoolingTemp = coolingTemp,
            PouringTemp = pouringTemp
        };
        
        exception.WithDetail("HeatingTemp", heatingTemp)
            .WithDetail("CoolingTemp", coolingTemp)
            .WithDetail("PouringTemp", pouringTemp);
        
        return exception;
    }

    private static string GetMessage(
        string temperatureType,
        decimal value,
        string rule,
        decimal? min,
        decimal? max)
    {
        if (min.HasValue && max.HasValue)
        {
            return $"Invalid {temperatureType} temperature: {value}°C. {rule}. " +
                   $"Allowed range: {min.Value}°C - {max.Value}°C.";
        }
        
        return $"Invalid {temperatureType} temperature: {value}°C. {rule}.";
    }

    /// <summary>
    /// Represents related recipe temperatures.
    /// </summary>
    public class RecipeTemperatures
    {
        public decimal HeatingTemp { get; set; }
        public decimal CoolingTemp { get; set; }
        public decimal PouringTemp { get; set; }
    }
}
