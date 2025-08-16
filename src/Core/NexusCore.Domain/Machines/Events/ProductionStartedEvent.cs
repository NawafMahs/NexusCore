using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Events;

/// <summary>
/// Event raised when production is started on a machine.
/// </summary>
public sealed class ProductionStartedEvent : DomainEvent
{
    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The ID of the recipe being used.
    /// </summary>
    public Guid RecipeId { get; }

    /// <summary>
    /// The recipe code.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// The recipe name.
    /// </summary>
    public string RecipeName { get; }

    /// <summary>
    /// The batch number for this production run.
    /// </summary>
    public string BatchNumber { get; }

    /// <summary>
    /// The operator who started production.
    /// </summary>
    public string Operator { get; }

    /// <summary>
    /// The estimated cycle time in minutes.
    /// </summary>
    public int EstimatedCycleTimeMinutes { get; }

    /// <summary>
    /// Target temperatures for the production.
    /// </summary>
    public ProductionTemperatures Temperatures { get; }

    /// <summary>
    /// The total batches produced before this one.
    /// </summary>
    public int PreviousBatchCount { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductionStartedEvent"/> class.
    /// </summary>
    public ProductionStartedEvent(
        Guid machineId,
        string serialNumber,
        Guid recipeId,
        string recipeCode,
        string recipeName,
        string batchNumber,
        string @operator,
        int estimatedCycleTimeMinutes,
        decimal heatingTemp,
        decimal coolingTemp,
        decimal pouringTemp,
        int previousBatchCount)
        : base(machineId, "Machine")
    {
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        RecipeId = recipeId;
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        RecipeName = recipeName ?? throw new ArgumentNullException(nameof(recipeName));
        BatchNumber = batchNumber ?? throw new ArgumentNullException(nameof(batchNumber));
        Operator = @operator ?? throw new ArgumentNullException(nameof(@operator));
        EstimatedCycleTimeMinutes = estimatedCycleTimeMinutes;
        Temperatures = new ProductionTemperatures(heatingTemp, coolingTemp, pouringTemp);
        PreviousBatchCount = previousBatchCount;
        
        SetTriggeredBy(@operator);
        AddMetadata("RecipeId", recipeId);
        AddMetadata("BatchNumber", batchNumber);
    }

    /// <summary>
    /// Represents the target temperatures for production.
    /// </summary>
    public class ProductionTemperatures
    {
        public decimal HeatingTemp { get; }
        public decimal CoolingTemp { get; }
        public decimal PouringTemp { get; }

        public ProductionTemperatures(decimal heatingTemp, decimal coolingTemp, decimal pouringTemp)
        {
            HeatingTemp = heatingTemp;
            CoolingTemp = coolingTemp;
            PouringTemp = pouringTemp;
        }
    }
}

