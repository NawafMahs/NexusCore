using NexusCore.Application.Branches.Commands.UpdateBranch;
using NexusCore.Application.Services.Interfaces.Branches;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Branches;

namespace NexusCore.Application.Services.Implementations.Branches;

/// <summary>
/// Service for updating branch entities.
/// </summary>
internal class BranchUpdateService : IBranchUpdateService
{
    private readonly IBranchWriteOnlyRepository _repository;

    public BranchUpdateService(IBranchWriteOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <inheritdoc />
    public async Task<Result<Branch>> UpdateBranchAsync(UpdateBranchCommand request)
    {
        try
        {
            // Update branch properties using repository methods
            await _repository.UpdateNameAsync(request.Id, request.Name);
            await _repository.UpdateAddressAsync(request.Id, request.Address);
            await _repository.UpdatePhoneNumberAsync(request.Id, request.PhoneNumber);
            await _repository.UpdateEmailAsync(request.Id, request.Email);

            // Note: We cannot create a Branch instance without the Company reference
            // The actual branch update should be handled in the command handler
            // where we can properly fetch the branch, update it, and save it
            // This service should be refactored or removed
            
            return Result<Branch>.Error("Branch update must be performed through the handler with proper entity fetching");
        }
        catch (Exception ex)
        {
            return Result<Branch>.Error($"Failed to update branch: {ex.Message}");
        }
    }
}
