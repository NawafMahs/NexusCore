using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Companies;
using NexusCore.Query.Application.Company.Queries;
using NexusCore.Query.Extensions;
using NexusCore.Query.Projections;
using NexusCore.Query.QueriesModel.Company;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.Company.Handlers;

/// <summary>
/// Handler for processing GetCompaniesQuery requests.
/// </summary>
internal class GetCompaniesQueryHandler : IRequestHandler<GetCompaniesQuery, Result<PaginatedList<CompanyQueryModel>>>
{
    private readonly ICompanyReadOnlyRepository _repository;

    public GetCompaniesQueryHandler(ICompanyReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<PaginatedList<CompanyQueryModel>>> Handle(GetCompaniesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get the base query with projection
            var query = _repository.GetAll(CompanyProjection.ToQueryModel());

            // Apply filtering based on active status if requested
            if (request.ActiveOnly)
            {
                query = query.Where(c => c.IsActive);
            }

            // Apply pagination
            var pagedResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return Result<PaginatedList<CompanyQueryModel>>.Success(pagedResult, Resources.SuccessMessages.RetrievedMultiple);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<CompanyQueryModel>>.Error($"Error retrieving companies: {ex.Message}");
        }
    }
}
