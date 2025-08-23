using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Responses;

/// <summary>
/// Response returned after successfully deleting a branch.
/// </summary>
public record DeletedBranchResponse(bool Successful) : IResponse;
