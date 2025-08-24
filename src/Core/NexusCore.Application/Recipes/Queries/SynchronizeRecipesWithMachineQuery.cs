using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.IntegrationEvents;

namespace NexusCore.Application.Recipes.Queries;

/// <summary>
/// Query to synchronize recipes between NexusCore and a specific machine.
/// </summary>
public sealed class SynchronizeRecipesWithMachineQuery : IRequest<Result<SynchronizeRecipesWithMachineResponse>>
{
    /// <summary>
    /// The ID of the machine to synchronize with.
    /// </summary>
    public Guid MachineId { get; set; }

    /// <summary>
    /// The user initiating the synchronization.
    /// </summary>
    public string InitiatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Optional timeout in seconds for the operation (default: 120 seconds).
    /// </summary>
    public int TimeoutSeconds { get; set; } = 120;
}

/// <summary>
/// Response for recipe synchronization operation.
/// </summary>
public sealed class SynchronizeRecipesWithMachineResponse
{
    /// <summary>
    /// The ID of the machine that was synchronized.
    /// </summary>
    public Guid MachineId { get; set; }

    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string MachineSerialNumber { get; set; } = string.Empty;

    /// <summary>
    /// The user who initiated the synchronization.
    /// </summary>
    public string InitiatedBy { get; set; } = string.Empty;

    /// <summary>
    /// When the synchronization was initiated.
    /// </summary>
    public DateTime InitiatedAt { get; set; }

    /// <summary>
    /// When the synchronization was completed.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Whether the synchronization was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// The number of recipes found on the machine.
    /// </summary>
    public int MachineRecipesFound { get; set; }

    /// <summary>
    /// The number of recipes that are in sync.
    /// </summary>
    public int RecipesInSync { get; set; }

    /// <summary>
    /// The number of recipes that are out of sync.
    /// </summary>
    public int RecipesOutOfSync { get; set; }

    /// <summary>
    /// The recipes found on the machine.
    /// </summary>
    public List<MachineRecipeDto> MachineRecipes { get; set; } = new();

    /// <summary>
    /// Error message if the synchronization failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// The total synchronization time in milliseconds.
    /// </summary>
    public long SynchronizationTimeMs => CompletedAt.HasValue 
        ? (long)(CompletedAt.Value - InitiatedAt).TotalMilliseconds 
        : 0;
}
