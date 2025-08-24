using FluentValidation;
using MediatR;
using NexusCore.Application.Branches.Commands;
using NexusCore.Application.Extensions;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Branches;

namespace NexusCore.Application.Branches.Handlers;

/// <summary>
/// Handler for processing UpdateBranchContactInfoCommand requests.
/// </summary>
internal class UpdateBranchContactInfoCommandHandler : IRequestHandler<UpdateBranchContactInfoCommand, Result>
{
    private readonly IBranchWriteOnlyRepository _branchWriteOnlyRepository;
    private readonly IBranchReadOnlyRepository _branchReadOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateBranchContactInfoCommand> _validator;

    public UpdateBranchContactInfoCommandHandler(
        IBranchWriteOnlyRepository branchWriteOnlyRepository,
        IBranchReadOnlyRepository branchReadOnlyRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateBranchContactInfoCommand> validator)
    {
        _branchWriteOnlyRepository = branchWriteOnlyRepository ?? throw new ArgumentNullException(nameof(branchWriteOnlyRepository));
        _branchReadOnlyRepository = branchReadOnlyRepository ?? throw new ArgumentNullException(nameof(branchReadOnlyRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result> Handle(UpdateBranchContactInfoCommand request, CancellationToken cancellationToken)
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

            // Update only the provided properties
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                await _branchWriteOnlyRepository.UpdateNameAsync(request.Id, request.Name);
            }

            if (request.Address != null)
            {
                await _branchWriteOnlyRepository.UpdateAddressAsync(request.Id, request.Address);
            }

            if (request.PhoneNumber != null)
            {
                await _branchWriteOnlyRepository.UpdatePhoneNumberAsync(request.Id, request.PhoneNumber);
            }

            if (request.Email != null)
            {
                await _branchWriteOnlyRepository.UpdateEmailAsync(request.Id, request.Email);
            }

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.SuccessWithMessage("Branch contact information updated successfully.");
        }
        catch (Exception ex)
        {
            return Result.Error($"Failed to update branch contact information: {ex.Message}");
        }
    }
}
