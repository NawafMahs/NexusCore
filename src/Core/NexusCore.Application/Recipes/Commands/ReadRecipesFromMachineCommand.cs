using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Recipes.IntegrationEvents;

namespace NexusCore.Application.Recipes.Commands;

/// <summary>
/// Command to read/retrieve recipes from a specific machine via RabbitMQ messaging.
/// </summary>
public sealed class ReadRecipesFromMachineCommand : IRequest<Result<ReadRecipesFromMachineResponse>>
{
    /// <summary>
    /// The ID of the machine to read recipes from.
    /// </summary>
    public Guid MachineId { get; set; }

    /// <summary>
    /// The user initiating the recipe reading operation.
    /// </summary>
    public string InitiatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Optional timeout in seconds for the operation (default: 30 seconds).
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Whether to include inactive recipes in the response.
    /// </summary>
    public bool IncludeInactive { get; set; } = false;
}

/// <summary>
/// Response for reading recipes from a machine.
/// </summary>
public sealed class ReadRecipesFromMachineResponse
{
    /// <summary>
    /// The ID of the machine that recipes were read from.
    /// </summary>
    public Guid MachineId { get; set; }

    /// <summary>
    /// The serial number of the machine.
    /// </summary>
    public string MachineSerialNumber { get; set; } = string.Empty;

    /// <summary>
    /// The recipes retrieved from the machine.
    /// </summary>
    public List<MachineRecipeDto> Recipes { get; set; } = new();

    /// <summary>
    /// When the operation was initiated.
    /// </summary>
    public DateTime InitiatedAt { get; set; }

    /// <summary>
    /// When the operation was completed.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// The user who initiated the operation.
    /// </summary>
    public string InitiatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Whether the operation was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Error message if the operation failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// The total number of recipes found on the machine.
    /// </summary>
    public int TotalRecipesCount => Recipes.Count;

    /// <summary>
    /// The number of active recipes on the machine.
    /// </summary>
    public int ActiveRecipesCount => Recipes.Count(r => r.IsActive);
}


