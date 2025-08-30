using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Query.Application.Machine.Queries;
using NexusCore.Query.Projections;
using NexusCore.Query.QueriesModel.Machine;
using NexusCore.Query.Extensions;
using NexusCore.Utilities;
namespace NexusCore.Query.Application.Machine.Handlers;

internal class GetMachinesQueryHandler(IMachineReadOnlyRepository repository)
    : IRequestHandler<GetMachinesQuery, Result<PaginatedList<MachineQueryModel>>>
{
    
    public async Task<Result<PaginatedList<MachineQueryModel>>> Handle(GetMachinesQuery request, CancellationToken cancellationToken)
    {
        var query = repository.GetAll(MachineProjection.ToQueryModel());

        var pagedResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);

        return Result<PaginatedList<MachineQueryModel>>.Success(pagedResult, Resources.SuccessMessages.RetrievedMultiple);
    }
}

