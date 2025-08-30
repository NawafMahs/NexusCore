using FluentValidation;
using MediatR;
using NexusCore.Application.Branches.Commands;
using NexusCore.Application.Extensions;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Utilities;

namespace NexusCore.Application.Branches.Handlers;

/// <summary>
/// Handler for the <see cref="UpdateBranchCommand"/> to update an existing branch.
/// </summary>
internal class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, Result<Guid>>
{
    private readonly IBranchWriteOnlyRepository _writeRepository;
    private readonly IBranchReadOnlyRepository _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateBranchCommand> _validator;

    public UpdateBranchCommandHandler(
        IBranchWriteOnlyRepository writeRepository,
        IBranchReadOnlyRepository readRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateBranchCommand> validator)
    {
        _writeRepository = writeRepository ?? throw new ArgumentNullException(nameof(writeRepository));
        _readRepository = readRepository ?? throw new ArgumentNullException(nameof(readRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result<Guid>> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        // Validate request
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<Guid>.Invalid(validationResult.AsErrors());
        }

        try
        {
            // Verify branch exists
            if (!await _readRepository.AnyAsync(request.Id))
            {
                return Result<Guid>.Error($"Branch with ID {request.Id} not found.");
            }
            
            // Update branch properties using repository methods
            await _writeRepository.UpdateNameAsync(request.Id, request.Name);
            await _writeRepository.UpdateAddressAsync(request.Id, request.Address);
            await _writeRepository.UpdatePhoneNumberAsync(request.Id, request.PhoneNumber);
            await _writeRepository.UpdateEmailAsync(request.Id, request.Email);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(request.Id, Resources.SuccessMessages.Updated);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Error($"Failed to update branch: {ex.Message}");
        }
    }
}