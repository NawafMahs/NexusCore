using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.IntegrationEvents;

/// <summary>
/// Integration event for machine recipe deployment responses.
/// </summary>
public sealed class MachineRecipeDeploymentResponseIntegrationEvent : IntegrationEvent
{
    public string MachineSerialNumber { get; }
    public new string CorrelationId { get; }
    public bool Success { get; }
    public string? ErrorMessage { get; }
    public string? MachineResponse { get; }
    public bool RecipeActivated { get; }

    public MachineRecipeDeploymentResponseIntegrationEvent(
        string machineSerialNumber,
        string correlationId,
        bool success,
        string? errorMessage = null,
        string? machineResponse = null,
        bool recipeActivated = false)
        : base(Guid.NewGuid(), "MachineRecipeDeploymentResponse", "Machine")
    {
        MachineSerialNumber = machineSerialNumber;
        CorrelationId = correlationId;
        Success = success;
        ErrorMessage = errorMessage;
        MachineResponse = machineResponse;
        RecipeActivated = recipeActivated;
        
        SetCorrelationId(Guid.Parse(correlationId));
        AddMetadata("MachineSerialNumber", machineSerialNumber);
        AddMetadata("Success", success);
    }
}
