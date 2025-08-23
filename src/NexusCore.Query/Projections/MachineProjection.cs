using NexusCore.Domain.Machines.Entities;
using NexusCore.Query.QueriesModel.Machine;
using System.Linq.Expressions;

namespace NexusCore.Query.Projections;

internal static class MachineProjection
{
    internal static Expression<Func<Machine, MachineQueryModel>> ToQueryModel(int pageNumber = 1, int pageSize = 10)
    {
        return machine => new MachineQueryModel(
            pageNumber,
            pageSize,
            machine.IsActive,
            machine.Status,
            machine.Name,
            string.Empty,
            string.Empty,
            true
            );
    }
}
