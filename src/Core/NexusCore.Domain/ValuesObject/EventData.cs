using NexusCore.Domain.Recipes.Entities;
using System;
using System.Text.Json;

namespace NexusCore.Domain.ValuesObject;

public class EventData
{
    public int? RecipeRef { get; set; }
    public Temperature? Temperature { get; set; }
    public string? CustomData { get; set; }

    // Navigation properties
    public Recipe? Recipe { get; set; }

    // Enum لتحديد نوع البيانات المخصصة
    public EventDataType EventDataType { get; set; }

    /// <summary>
    /// تحويل البيانات المخصصة إلى كائن ذو نوع قوي
    /// </summary>
    public T? GetCustomData<T>() where T : class
    {
        if (string.IsNullOrEmpty(CustomData))
            return null;

        try
        {
            return JsonSerializer.Deserialize<T>(CustomData);
        }
        catch (JsonException ex)
        {
            // Log the error for debugging
            Console.WriteLine($"Error deserializing CustomData: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// الحصول على البيانات المخصصة بناءً على نوع الحدث
    /// </summary>
    public object? GetTypedCustomData()
    {
        return EventDataType switch
        {
            EventDataType.Pump => GetCustomData<PumpEventData>(),
            EventDataType.Recipe => GetCustomData<RecipeEventData>(),
            EventDataType.Sensor => GetCustomData<SensorEventData>(),
            _ => null
        };
    }
}