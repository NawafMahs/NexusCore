using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.Machine;

namespace NexusCore.Query.Application.Machine.Queries;

public record GetMachinesQuery : IRequest<Result<IQueryable<MachineQueryModel>>>;
