using NexusCore.Domain.Machines.Entities;
using NexusCore.Query.QueriesModel.MachineType;
using System.Linq.Expressions;

namespace NexusCore.Query.Projections;

/// <summary>
/// Provides projection expressions for converting MachineType entities to query models.
/// </summary>
internal static class MachineTypeProjection
{
    /// <summary>
    /// Returns an expression that projects a MachineType entity to a MachineTypeQueryModel.
    /// </summary>
    /// <returns>Expression to convert MachineType to MachineTypeQueryModel.</returns>
    internal static Expression<Func<MachineType, MachineTypeQueryModel>> ToQueryModel()
    {
        return machineType => new MachineTypeQueryModel(
            machineType.Id,
            machineType.TypeName,
            machineType.Description,
            machineType.Manufacturer,
            machineType.ModelSeries,
            machineType.MaxPowerCapacity,
            machineType.VoltageRange,
            machineType.FrequencyRange,
            machineType.Weight,
            machineType.Dimensions,
            machineType.SafetyFeatures,
            machineType.MaintenanceRequirements,
            machineType.IsActive,
            machineType.CreatedAt,
            machineType.UpdatedAt
        );
    }
}


