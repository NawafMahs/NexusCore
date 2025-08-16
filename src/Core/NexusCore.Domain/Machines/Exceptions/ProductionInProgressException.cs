using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Exceptions;

/// <summary>
/// Exception thrown when an operation cannot be performed because production is in progress.
/// </summary>
public sealed class ProductionInProgressException : DomainException
{
    /// <summary>
    /// The machine ID.
    /// </summary>
    public Guid MachineId { get; }

    /// <summary>
    /// The machine serial number.
    /// </summary>
    public string SerialNumber { get; }

    /// <summary>
    /// The current batch number.
    /// </summary>
    public string BatchNumber { get; }

    /// <summary>
    /// The recipe being used.
    /// </summary>
    public string RecipeCode { get; }

    /// <summary>
    /// When production started.
    /// </summary>
    public DateTime ProductionStartedAt { get; }

    /// <summary>
    /// The elapsed production time.
    /// </summary>
    public TimeSpan ElapsedTime { get; }

    /// <summary>
    /// The attempted operation.
    /// </summary>
    public string AttemptedOperation { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductionInProgressException"/> class.
    /// </summary>
    public ProductionInProgressException(
        Guid machineId,
        string serialNumber,
        string batchNumber,
        string recipeCode,
        DateTime productionStartedAt,
        string attemptedOperation)
        : base(
            $"Cannot perform '{attemptedOperation}' on machine '{serialNumber}' while production is in progress. " +
            $"Current batch: {batchNumber}.",
            "MACHINE_PRODUCTION_IN_PROGRESS")
    {
        MachineId = machineId;
        SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
        BatchNumber = batchNumber ?? throw new ArgumentNullException(nameof(batchNumber));
        RecipeCode = recipeCode ?? throw new ArgumentNullException(nameof(recipeCode));
        ProductionStartedAt = productionStartedAt;
        ElapsedTime = DateTime.UtcNow - productionStartedAt;
        AttemptedOperation = attemptedOperation ?? throw new ArgumentNullException(nameof(attemptedOperation));
        
        WithDetail("MachineId", machineId)
            .WithDetail("SerialNumber", serialNumber)
            .WithDetail("BatchNumber", batchNumber)
            .WithDetail("RecipeCode", recipeCode)
            .WithDetail("ElapsedMinutes", (int)ElapsedTime.TotalMinutes)
            .WithDetail("Operation", attemptedOperation);
    }
}


