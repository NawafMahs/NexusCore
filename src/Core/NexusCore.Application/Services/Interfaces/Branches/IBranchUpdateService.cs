using NexusCore.Application.Branches.Commands.UpdateBranch;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;

namespace NexusCore.Application.Services.Interfaces.Branches;

/// <summary>
/// Service interface for updating branch entities.
/// </summary>
public interface IBranchUpdateService
{
    /// <summary>
    /// Updates an existing branch with new information.
    /// </summary>
    /// <param name="request">The command containing update information.</param>
    /// <returns>Result containing the updated branch or error details.</returns>
    Task<Result<Branch>> UpdateBranchAsync(UpdateBranchCommand request);
}
