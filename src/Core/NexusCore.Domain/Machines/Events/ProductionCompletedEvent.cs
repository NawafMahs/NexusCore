using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Events;

/// <summary>
/// Event raised when production is completed on a machine.
/// </summary>
public sealed class ProductionCompletedEvent : DomainEvent
{
    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The batch number that was completed.
    /// </summary>
    public string BatchNumber { get; }

    /// <summary>
    /// The recipe that was used.
    /// </summary>
    public Guid RecipeId { get; }

    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// When production started.
    /// </summary>
    public DateTime ProductionStartedAt { get; }

    /// <summary>
    /// The actual duration in hours.
    /// </summary>
    public decimal ActualDurationHours { get; }

    /// <summary>
    /// The operator who stopped production.
    /// </summary>
    public string Operator { get; }

    /// <summary>
    /// The reason for stopping (if any).
    /// </summary>
    public string? StopReason { get; }

    /// <summary>
    /// Whether the production was completed successfully.
    /// </summary>
    public bool WasSuccessful { get; }

    /// <summary>
    /// The total operating hours after this production.
    /// </summary>
    public decimal TotalOperatingHours { get; }

    /// <summary>
    /// The total number of batches produced including this one.
    /// </summary>
    public int TotalBatchesProduced { get; }

    /// <summary>
    /// Quality metrics for the batch.
    /// </summary>
    public BatchQualityMetrics? QualityMetrics { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductionCompletedEvent"/> class.
    /// </summary>
    public ProductionCompletedEvent(
        Guid machineId,
        string serialNumber,
        string batchNumber,
        Guid recipeId,
        string recipeCode,
        DateTime productionStartedAt,
        decimal actualDurationHours,
        string @operator,
        string? stopReason,
        bool wasSuccessful,
        decimal totalOperatingHours,
        int totalBatchesProduced)
        : base(machineId, "Machine")
    {
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        BatchNumber = batchNumber ?? throw new ArgumentNullException(nameof(batchNumber));
        RecipeId = recipeId;
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        ProductionStartedAt = productionStartedAt;
        ActualDurationHours = actualDurationHours;
        Operator = @operator ?? throw new ArgumentNullException(nameof(@operator));
        StopReason = stopReason;
        WasSuccessful = wasSuccessful;
        TotalOperatingHours = totalOperatingHours;
        TotalBatchesProduced = totalBatchesProduced;
        
        SetTriggeredBy(@operator);
        AddMetadata("BatchNumber", batchNumber);
        AddMetadata("Duration", actualDurationHours);
        AddMetadata("Success", wasSuccessful);
    }

    /// <summary>
    /// Represents quality metrics for a completed batch.
    /// </summary>
    public class BatchQualityMetrics
    {
        public decimal? AverageTemperature { get; set; }
        public decimal? TemperatureVariance { get; set; }
        public int? DefectCount { get; set; }
        public decimal? YieldPercentage { get; set; }
        public string? QualityGrade { get; set; }
    }
}

