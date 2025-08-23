using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Services.Interfaces.Branches;

/// <summary>
/// Service interface for deleting branch entities.
/// </summary>
public interface IBranchDeleteService
{
    /// <summary>
    /// Deletes a branch by its ID.
    /// </summary>
    /// <param name="id">The ID of the branch to delete.</param>
    /// <returns>Result indicating success or failure of the deletion operation.</returns>
    Task<Result<bool>> DeleteBranchAsync(Guid id);
}
