using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Branches;

namespace NexusCore.Application.Branches.Queries.GetBranches;

/// <summary>
/// Handler for the <see cref="GetBranchesQuery"/> to retrieve branches based on filters.
/// </summary>
internal class GetBranchesQueryHandler : IRequestHandler<GetBranchesQuery, Result<List<Branch>>>
{
    private readonly IBranchReadOnlyRepository _repository;

    public GetBranchesQueryHandler(IBranchReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<List<Branch>>> Handle(GetBranchesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            List<Branch> branches;

            // Handle different query scenarios based on parameters
            if (request.CompanyId.HasValue)
            {
                if (request.ActiveOnly)
                {
                    branches = await _repository.GetActiveByCompanyIdAsync(request.CompanyId.Value);
                }
                else
                {
                    branches = await _repository.GetByCompanyIdAsync(request.CompanyId.Value);
                }
            }
            else
            {
                if (request.ActiveOnly)
                {
                    branches = await _repository.GetAllActiveAsync();
                }
                else
                {
                    branches = await _repository.GetAllAsync();
                }
            }

            return Result<List<Branch>>.Success(branches);
        }
        catch (Exception ex)
        {
            return Result<List<Branch>>.Error($"Error retrieving branches: {ex.Message}");
        }
    }
}
