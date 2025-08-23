using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Branches.Responses;

public record CreatedBranchResponse(Guid Id) : IResponse;