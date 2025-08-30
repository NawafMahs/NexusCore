using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Companies;
using NexusCore.Query.Application.Company.Queries;
using NexusCore.Query.Projections;
using NexusCore.Query.QueriesModel.Company;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.Company.Handlers;

/// <summary>
/// Handler for processing GetCompanyByIdQuery requests.
/// </summary>
internal class GetCompanyByIdQueryHandler : IRequestHandler<GetCompanyByIdQuery, Result<CompanyQueryModel>>
{
    private readonly ICompanyReadOnlyRepository _repository;

    public GetCompanyByIdQueryHandler(ICompanyReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<CompanyQueryModel>> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var company = await _repository.GetAsync(
                predicate: c => c.Id == request.Id,
                selector: CompanyProjection.ToQueryModel());

            if (company == null)
            {
                return Result<CompanyQueryModel>.Error($"Company with ID {request.Id} not found.");
            }

            return Result<CompanyQueryModel>.Success(company, Resources.SuccessMessages.Retrieved);
        }
        catch (Exception ex)
        {
            return Result<CompanyQueryModel>.Error($"Error retrieving company: {ex.Message}");
        }
    }
}
