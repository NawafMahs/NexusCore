using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Branches;

namespace NexusCore.Application.Branches.Queries.GetBranch;

/// <summary>
/// Handler for the <see cref="GetBranchQuery"/> to retrieve a specific branch.
/// </summary>
internal class GetBranchQueryHandler : IRequestHandler<GetBranchQuery, Result<Branch>>
{
    private readonly IBranchReadOnlyRepository _repository;

    public GetBranchQueryHandler(IBranchReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<Branch>> Handle(GetBranchQuery request, CancellationToken cancellationToken)
    {
        var branch = await _repository.GetByIdAsync(request.Id);

        if (branch == null)
        {
            return Result<Branch>.Error($"Branch with ID {request.Id} not found.");
        }

        return Result<Branch>.Success(branch);
    }
}
