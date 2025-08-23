using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Responses;

/// <summary>
/// Response returned after successfully updating a branch.
/// </summary>
public record UpdatedBranchResponse(Guid Id) : IResponse;
