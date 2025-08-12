namespace NexusCore.Domain.ValuesObject;

// هذه Value Objects - تخزن قيم البيانات
public class PumpEventData
{
    public string Component { get; set; } = default!;
    public string Action { get; set; } = default!;
    public string ErrorCode { get; set; } = default!;
    public bool MaintenanceRequired { get; set; }
    public string? RecommendedAction { get; set; }
}

// للبيانات المتعلقة بالوصفات
public class RecipeEventData
{
    public string Action { get; set; } = default!;
    public string BatchNumber { get; set; } = default!;
    public int ExpectedDuration { get; set; }
    public decimal TargetTemperature { get; set; }
    public string? Notes { get; set; }
}

// للبيانات المتعلقة بأجهزة الاستشعار
public class SensorEventData
{
    public string SensorId { get; set; } = default!;
    public string SensorType { get; set; } = default!;
    public string Status { get; set; } = default!;
    public string ReadingQuality { get; set; } = default!;
    public DateTime? CalibrationDate { get; set; }
}