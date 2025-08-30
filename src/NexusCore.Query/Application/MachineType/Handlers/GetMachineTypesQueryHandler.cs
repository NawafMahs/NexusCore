using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.Application.MachineType.Queries;
using NexusCore.Query.QueriesModel.MachineType;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Query.Extensions;
using NexusCore.Query.Projections;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.MachineType.Handlers;

/// <summary>
/// Handler for processing GetMachineTypesQuery requests.
/// </summary>
internal class GetMachineTypesQueryHandler : IRequestHandler<GetMachineTypesQuery, Result<PaginatedList<MachineTypeQueryModel>>>
{
    private readonly IMachineTypeReadOnlyRepository _repository;

    public GetMachineTypesQueryHandler(IMachineTypeReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<PaginatedList<MachineTypeQueryModel>>> Handle(
        GetMachineTypesQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Get the base query with projection
            var query = _repository.GetAll(MachineTypeProjection.ToQueryModel());

            // Apply filtering based on query parameters
            if (request.ActiveOnly)
            {
                query = query.Where(mt => mt.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchTerm = request.SearchTerm.Trim().ToLower();
                query = query.Where(mt => 
                    mt.TypeName.ToLower().Contains(searchTerm) ||
                    mt.Description.ToLower().Contains(searchTerm) ||
                    mt.Manufacturer.ToLower().Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(request.Manufacturer))
            {
                query = query.Where(mt => mt.Manufacturer == request.Manufacturer.Trim());
            }

            if (!string.IsNullOrWhiteSpace(request.ModelSeries))
            {
                query = query.Where(mt => mt.ModelSeries == request.ModelSeries.Trim());
            }

            // Apply pagination
            var pagedResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return Result<PaginatedList<MachineTypeQueryModel>>.Success(pagedResult, Resources.SuccessMessages.RetrievedMultiple);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<MachineTypeQueryModel>>.Error($"Failed to retrieve machine types: {ex.Message}");
        }
    }
}
