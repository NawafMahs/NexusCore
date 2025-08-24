using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.IntegrationEvents;

/// <summary>
/// Integration event for requesting recipe deployment to a machine.
/// </summary>
public sealed class MachineRecipeDeploymentRequestIntegrationEvent : IntegrationEvent
{
    public string MachineSerialNumber { get; }
    public string DeploymentCorrelationId { get; }
    public object DeploymentData { get; }

    public MachineRecipeDeploymentRequestIntegrationEvent(
        string machineSerialNumber,
        string correlationId,
        object deploymentData)
        : base(Guid.NewGuid(), "MachineRecipeDeploymentRequest", "NexusCore.Dashboard")
    {
        MachineSerialNumber = machineSerialNumber;
        DeploymentCorrelationId = correlationId;
        DeploymentData = deploymentData;
        
        SetCorrelationId(Guid.Parse(correlationId));
        AddMetadata("MachineSerialNumber", machineSerialNumber);
    }
}
