using NexusCore.Application.Branches.Commands;
using NexusCore.Application.Services.Interfaces.Branches;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Companies;

namespace NexusCore.Application.Services.Implementations.Branches;

internal class BrancheCreateService : IBrancheCreateService
{
    private readonly ICompanyReadOnlyRepository _companyRepository;

    public BrancheCreateService(ICompanyReadOnlyRepository companyRepository)
    {
        _companyRepository = companyRepository ?? throw new ArgumentNullException(nameof(companyRepository));
    }

    public Result<Branch> CreateBranche(CreateBranchCommand request)
    {
        try
        {
            // Create a branch creation request (validates input but doesn't require a Company instance)
            var branchRequest = Branch.CreateWithCompanyId(
                request.Name,
                request.Address,
                request.PhoneNumber,
                request.Email,
                request.CompanyId);
            
            // Note: The actual branch creation needs to be done in the handler
            // where we can fetch the company and create the branch properly
            // For now, returning an error to indicate this service needs refactoring
            return Result<Branch>.Error("Branch creation must be completed in the handler with company context");
        }
        catch (Exception ex)
        {
            return Result<Branch>.Error($"Failed to create branch: {ex.Message}");
        }
    }
}