using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Domain.Repositories.Companies;
using NexusCore.Query.Application.Branch.Queries;
using NexusCore.Query.Extensions;
using NexusCore.Query.Projections;
using NexusCore.Query.QueriesModel.Branch;
using System.Linq.Expressions;

namespace NexusCore.Query.Application.Branch.Handlers;

/// <summary>
/// Handler for processing GetBranchesQuery requests.
/// </summary>
internal class GetBranchesQueryHandler : IRequestHandler<GetBranchesQuery, Result<PaginatedList<BranchQueryModel>>>
{
    private readonly IBranchReadOnlyRepository _repository;
    private readonly ICompanyReadOnlyRepository _companyRepository;

    public GetBranchesQueryHandler(IBranchReadOnlyRepository repository, ICompanyReadOnlyRepository companyRepository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _companyRepository = companyRepository ?? throw new ArgumentNullException(nameof(companyRepository));
    }

    public async Task<Result<PaginatedList<BranchQueryModel>>> Handle(GetBranchesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Validate company exists if CompanyId is provided
            if (request.CompanyId.HasValue)
            {
                var companyExists = await _companyRepository.AnyAsync(request.CompanyId.Value);
                if (!companyExists)
                {
                    return Result<PaginatedList<BranchQueryModel>>.Error($"Company with ID {request.CompanyId.Value} not found.");
                }
            }

            // Start with the base entity query (no projection yet)
            var entityQuery = _repository.GetAllQueryable();

            // Apply filters on entity properties BEFORE projection
            if (request.CompanyId.HasValue)
            {
                entityQuery = entityQuery.Where(b => b.CompanyRef == request.CompanyId.Value);
            }

            if (request.ActiveOnly)
            {
                entityQuery = entityQuery.Where(b => b.IsActive);
            }

            // Apply projection AFTER filtering
            var projectedQuery = entityQuery.Select(BranchProjection.ToQueryModel());

            // Apply pagination
            var pagedResult = await projectedQuery.ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return Result<PaginatedList<BranchQueryModel>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<BranchQueryModel>>.Error($"Error retrieving branches: {ex.Message}");
        }
    }
}
