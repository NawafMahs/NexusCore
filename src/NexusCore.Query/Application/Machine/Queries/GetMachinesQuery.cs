using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.Machine;

namespace NexusCore.Query.Application.Machine.Queries;

public record GetMachinesQuery(int PageNumber = 1, int PageSize = 10) : IRequest<Result<PaginatedList<MachineQueryModel>>>;
