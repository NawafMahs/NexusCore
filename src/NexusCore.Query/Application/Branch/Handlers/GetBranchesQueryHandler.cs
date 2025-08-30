using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Query.Application.Branch.Queries;
using NexusCore.Query.Extensions;
using NexusCore.Query.Projections;
using NexusCore.Query.QueriesModel.Branch;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.Branch.Handlers;

/// <summary>
/// Handler for processing GetBranchesQuery requests.
/// </summary>
internal class GetBranchesQueryHandler : IRequestHandler<GetBranchesQuery, Result<PaginatedList<BranchQueryModel>>>
{
    private readonly IBranchReadOnlyRepository _repository;

    public GetBranchesQueryHandler(IBranchReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<PaginatedList<BranchQueryModel>>> Handle(GetBranchesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get the base query with projection
            var query = _repository.GetAll(BranchProjection.ToQueryModel());

            // Apply filtering based on query parameters
            if (request.CompanyId.HasValue)
            {
                query = query.Where(b => b.CompanyId == request.CompanyId.Value);
            }

            if (request.ActiveOnly)
            {
                query = query.Where(b => b.IsActive);
            }

            // Apply pagination
            var pagedResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return Result<PaginatedList<BranchQueryModel>>.Success(pagedResult, Resources.SuccessMessages.RetrievedMultiple);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<BranchQueryModel>>.Error($"Error retrieving branches: {ex.Message}");
        }
    }
}
