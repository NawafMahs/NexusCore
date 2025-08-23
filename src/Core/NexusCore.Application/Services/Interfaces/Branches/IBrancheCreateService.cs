using NexusCore.Application.Branches.Commands;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;

namespace NexusCore.Application.Services.Interfaces.Branches;

public interface IBrancheCreateService
{
    Result<Branch> CreateBranche(CreateBranchCommand request);
}
