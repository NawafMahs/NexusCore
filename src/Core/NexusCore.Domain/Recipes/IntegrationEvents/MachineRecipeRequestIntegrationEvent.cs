using NexusCore.Domain.Common;

namespace NexusCore.Domain.Recipes.IntegrationEvents;

/// <summary>
/// Integration event for requesting recipes from a machine.
/// </summary>
public sealed class MachineRecipeRequestIntegrationEvent : IntegrationEvent
{
    public string MachineSerialNumber { get; }
    public string RequestCorrelationId { get; }
    public bool IncludeInactive { get; }

    public MachineRecipeRequestIntegrationEvent(
        string machineSerialNumber,
        string correlationId,
        bool includeInactive)
        : base(Guid.NewGuid(), "MachineRecipeRequest", "NexusCore.Dashboard")
    {
        MachineSerialNumber = machineSerialNumber;
        RequestCorrelationId = correlationId;
        IncludeInactive = includeInactive;
        
        SetCorrelationId(Guid.Parse(correlationId));
        AddMetadata("MachineSerialNumber", machineSerialNumber);
        AddMetadata("IncludeInactive", includeInactive);
    }
}
