using FluentValidation;
using MediatR;
using NexusCore.Application.Branches.Commands;
using NexusCore.Application.Extensions;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Branches;

namespace NexusCore.Application.Branches.Handlers;

/// <summary>
/// Handler for processing UpdateBranchNameCommand requests.
/// </summary>
internal class UpdateBranchNameCommandHandler : IRequestHandler<UpdateBranchNameCommand, Result>
{
    private readonly IBranchWriteOnlyRepository _branchWriteOnlyRepository;
    private readonly IBranchReadOnlyRepository _branchReadOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateBranchNameCommand> _validator;

    public UpdateBranchNameCommandHandler(
        IBranchWriteOnlyRepository branchWriteOnlyRepository,
        IBranchReadOnlyRepository branchReadOnlyRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateBranchNameCommand> validator)
    {
        _branchWriteOnlyRepository = branchWriteOnlyRepository ?? throw new ArgumentNullException(nameof(branchWriteOnlyRepository));
        _branchReadOnlyRepository = branchReadOnlyRepository ?? throw new ArgumentNullException(nameof(branchReadOnlyRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result> Handle(UpdateBranchNameCommand request, CancellationToken cancellationToken)
    {
        // Validate request
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        try
        {
            // Verify branch exists
            if (!await _branchReadOnlyRepository.AnyAsync(request.Id))
            {
                return Result.NotFound($"Branch with ID {request.Id} not found.");
            }

            // Update the branch name
            await _branchWriteOnlyRepository.UpdateNameAsync(request.Id, request.Value);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.SuccessWithMessage("Branch name updated successfully.");
        }
        catch (Exception ex)
        {
            return Result.Error($"Failed to update branch name: {ex.Message}");
        }
    }
}
