using NexusCore.Application.Services.Interfaces.Branches;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Utilities;

namespace NexusCore.Application.Services.Implementations.Branches;

/// <summary>
/// Service for deleting branch entities.
/// </summary>
internal class BranchDeleteService : IBranchDeleteService
{
    private readonly IBranchWriteOnlyRepository _repository;

    public BranchDeleteService(IBranchWriteOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <inheritdoc />
    public async Task<Result<bool>> DeleteBranchAsync(Guid id)
    {
        try
        {
            // First deactivate the branch - this is a soft delete approach
            await _repository.IsActiveAsync(id, false);
            
            // For a hard delete, you would use:
            // await _repository.RemoveByIdAsync(id);

            return Result<bool>.Success(true, Resources.SuccessMessages.Deleted);
        }
        catch (Exception ex)
        {
            return Result<bool>.Error($"Failed to delete branch: {ex.Message}");
        }
    }
}
