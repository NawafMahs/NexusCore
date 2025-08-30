using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Query.Application.Branch.Queries;
using NexusCore.Query.Projections;
using NexusCore.Query.QueriesModel.Branch;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.Branch.Handlers;

/// <summary>
/// Handler for processing GetBranchByIdQuery requests.
/// </summary>
internal class GetBranchByIdQueryHandler : IRequestHandler<GetBranchByIdQuery, Result<BranchQueryModel>>
{
    private readonly IBranchReadOnlyRepository _repository;

    public GetBranchByIdQueryHandler(IBranchReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<BranchQueryModel>> Handle(GetBranchByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var branch = await _repository.GetAsync(
                predicate: b => b.Id == request.Id,
                selector: BranchProjection.ToQueryModel());

            if (branch == null)
            {
                return Result<BranchQueryModel>.Error($"Branch with ID {request.Id} not found.");
            }

            return Result<BranchQueryModel>.Success(branch, Resources.SuccessMessages.Retrieved);
        }
        catch (Exception ex)
        {
            return Result<BranchQueryModel>.Error($"Error retrieving branch: {ex.Message}");
        }
    }
}
